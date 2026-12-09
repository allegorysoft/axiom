using System.Threading.Tasks;
using Allegory.Axiom.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Feature;

public class FeatureDefinitionProviderTests(
    IntegrationTestFixture fixture) :
    SharedIntegrationTest(fixture)
{
    protected IFeatureDefinitionProvider Provider => Fixture.Service<IFeatureDefinitionProvider>();

    [Fact]
    public void ShouldGetDefinitions()
    {
        var feature1 = Provider.Definitions[TestContributor.Feature1];
        var feature2 = Provider.Definitions[TestContributor.Feature2];
        var feature3 = Provider.Definitions[TestContributor.Feature3];

        feature1.IsPublic.ShouldBeTrue();

        feature2.IsPublic.ShouldBeFalse();

        feature3.DefaultValue.ShouldNotBeNull();
        feature3.DefaultValue!.Value.GetString().ShouldBe("default-value");
    }

    [Fact]
    public async Task ShouldCallContributeThenPostContribute()
    {
        var service = await Fixture.CreateServiceProviderAsync(c =>
        {
            c.Services.AddSingleton<IFeatureDefinitionContributor, OverrideContributor>();
        });

        var provider = service.GetRequiredService<IFeatureDefinitionProvider>();

        var feature3 = provider.Definitions[TestContributor.Feature3];
        feature3.DefaultValue!.Value.GetString().ShouldBe("override-value");
    }
}

[Dependency<IFeatureDefinitionContributor>]
file class TestContributor : IFeatureDefinitionContributor, ISingletonService
{
    public const string Feature1 = "TestFeature1";
    public const string Feature2 = "TestFeature2";
    public const string Feature3 = "TestFeature3";

    public void Contribute(FeatureDefinitionContext context)
    {
        context.Add(
            new FeatureDefinition(Feature1, isPublic: true),
            new FeatureDefinition(Feature2),
            FeatureDefinition.Create(Feature3, "default-value"));
    }
}

file class OverrideContributor : IFeatureDefinitionContributor
{
    public void Contribute(FeatureDefinitionContext context) { }

    public void PostContribute(FeatureDefinitionContext context)
    {
        if (context.Definitions.TryGetValue(TestContributor.Feature3, out var feature3))
        {
            context.Definitions[TestContributor.Feature3] = feature3.Clone("override-value");
        }
    }
}