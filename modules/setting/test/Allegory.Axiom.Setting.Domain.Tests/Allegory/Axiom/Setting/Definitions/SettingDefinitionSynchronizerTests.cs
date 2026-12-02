using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Setting;

public class SettingDefinitionSynchronizerTests(
    IntegrationTestFixture fixture) :
    IClassFixture<IntegrationTestFixture>
{
    protected SettingDefinitionSynchronizer Synchronizer => fixture.Service<SettingDefinitionSynchronizer>();

    protected ISettingDefinitionRecordRepository Repository { get; } =
        fixture.Service<ISettingDefinitionRecordRepository>();

    [Fact]
    public async Task ShouldSynchronize()
    {
        await fixture.RunInUnitOfWorkAsync(async _ =>
        {
            // Clean up existing definitions created by other tests.
            var definitions = await Repository.GetListAsync();
            await Repository.RemoveRangeAsync(definitions);
        });

        await fixture.RunInUnitOfWorkAsync(async _ =>
        {
            var definitions = await Repository.GetListAsync();
            definitions.ShouldBeEmpty();
        });

        // Definitions are provided by TestSettingDefinitionContributor
        await Synchronizer.SynchronizeAsync(TestContext.Current.CancellationToken);

        await fixture.RunInUnitOfWorkAsync(async _ =>
        {
            var result = await Repository.GetListAsync();
            var definitions = result.Select(d => d.Name).ToList();

            definitions.ShouldContain(TestSettingDefinitionContributor.Setting1);
            definitions.ShouldContain(TestSettingDefinitionContributor.Setting2);
            definitions.ShouldContain(TestSettingDefinitionContributor.Setting3);
        });
    }

    [Fact]
    public async Task ShouldReSynchronize()
    {
        await fixture.RunInUnitOfWorkAsync(async _ =>
        {
            var result = await Repository.GetListAsync();
            var definitions = result.Select(d => d.Name).ToList();

            definitions.ShouldNotContain(SettingDefinitionContributor.Setting1);
            result.Single(d => d.Name == TestSettingDefinitionContributor.Setting2).IsPublic.ShouldBeFalse();
        });

        var provider = await fixture.CreateServiceProviderAsync(b =>
        {
            b.Services.AddSingleton<ISettingDefinitionContributor, SettingDefinitionContributor>();
        });
        var repository = provider.GetRequiredService<ISettingDefinitionRecordRepository>();
        var synchronizer = provider.GetRequiredService<SettingDefinitionSynchronizer>();
        await synchronizer.SynchronizeAsync(TestContext.Current.CancellationToken);

        await fixture.RunInUnitOfWorkAsync(async _ =>
        {
            var result = await repository.GetListAsync();
            var definitions = result.Select(d => d.Name).ToList();

            definitions.ShouldContain(SettingDefinitionContributor.Setting1);
            result.Single(d => d.Name == TestSettingDefinitionContributor.Setting2).IsPublic.ShouldBeTrue();
        });
    }
}

file class SettingDefinitionContributor : ISettingDefinitionContributor
{
    public const string Setting1 = "A.Setting1";

    public void Contribute(SettingDefinitionContext context)
    {
        context.Add(new SettingDefinition(Setting1));
    }

    public void PostContribute(SettingDefinitionContext context)
    {
        if (context.Definitions.TryGetValue(TestSettingDefinitionContributor.Setting2, out var definition))
        {
            context.Definitions[TestSettingDefinitionContributor.Setting2] = definition.Clone(isPublic: true);
        }
    }
}