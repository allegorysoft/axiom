using System.Threading.Tasks;
using Allegory.Axiom.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Setting.Definitions;

public class SettingDefinitionProviderTests(IntegrationTestFixture fixture) : IClassFixture<IntegrationTestFixture>
{
    protected ISettingDefinitionProvider Provider => fixture.Service<ISettingDefinitionProvider>();

    [Fact]
    public void ShouldGetDefinitions()
    {
        var setting1 = Provider.Definitions[TestContributor.Setting1];
        var setting2 = Provider.Definitions[TestContributor.Setting2];
        var setting3 = Provider.Definitions[TestContributor.Setting3];

        setting1.IsPublic.ShouldBeTrue();
        setting1.IsEncrypted.ShouldBeFalse();

        setting2.IsPublic.ShouldBeFalse();
        setting2.IsEncrypted.ShouldBeTrue();

        setting3.DefaultValue.ShouldNotBeNull();
        setting3.DefaultValue!.Value.GetString().ShouldBe("default-value");
    }

    [Fact]
    public async Task ShouldCallContributeThenPostContribute()
    {
        var service = await fixture.CreateServiceProviderAsync(c =>
        {
            c.Services.AddSingleton<ISettingDefinitionContributor, OverrideContributor>();
        });

        var provider = service.GetRequiredService<ISettingDefinitionProvider>();

        var setting3 = provider.Definitions[TestContributor.Setting3];
        setting3.DefaultValue!.Value.GetString().ShouldBe("override-value");
    }
}

[Dependency<ISettingDefinitionContributor>]
file class TestContributor : ISettingDefinitionContributor, ISingletonService
{
    public const string Setting1 = "TestSetting1";
    public const string Setting2 = "TestSetting2";
    public const string Setting3 = "TestSetting3";

    public void Contribute(SettingDefinitionContext context)
    {
        context.Add(
            new SettingDefinition(Setting1, isPublic: true),
            new SettingDefinition(Setting2, isEncrypted: true),
            SettingDefinition.Create(Setting3, "default-value"));
    }
}

file class OverrideContributor : ISettingDefinitionContributor
{
    public void Contribute(SettingDefinitionContext context){ }

    public void PostContribute(SettingDefinitionContext context)
    {
        if (context.Definitions.TryGetValue(TestContributor.Setting3, out var setting3))
        {
            context.Definitions[TestContributor.Setting3] = setting3.Clone("override-value");
        }
    }
}