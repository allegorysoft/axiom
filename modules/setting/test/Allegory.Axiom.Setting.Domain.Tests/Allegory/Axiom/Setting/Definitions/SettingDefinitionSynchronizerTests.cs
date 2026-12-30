using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Setting;

public class SettingDefinitionSynchronizerTests(
    IntegrationTestFixture fixture) :
    SharedIntegrationTest(fixture)
{
    protected SettingDefinitionSynchronizer Synchronizer => Fixture.Service<SettingDefinitionSynchronizer>();

    protected ISettingDefinitionRecordRepository Repository =>
        Fixture.Service<ISettingDefinitionRecordRepository>();

    [Fact]
    public async Task ShouldSynchronize()
    {
        await Fixture.RunInUnitOfWorkAsync(async _ =>
        {
            // Clean up existing definitions created by other tests.
            var definitions = await Repository.GetListAsync();
            await Repository.RemoveRangeAsync(definitions);
        });

        await Fixture.RunInUnitOfWorkAsync(async _ =>
        {
            var definitions = await Repository.GetListAsync();
            definitions.ShouldBeEmpty();
        });

        // Definitions are provided by TestSettingDefinitionContributor
        await Synchronizer.SynchronizeAsync(TestContext.Current.CancellationToken);

        await Fixture.RunInUnitOfWorkAsync(async _ =>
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
        var provider = await Fixture.CreateServiceProviderAsync(postConfigure: b =>
        {
            b.Services.RemoveAll<ISettingDefinitionContributor>();
        });
        var synchronizer = provider.GetRequiredService<SettingDefinitionSynchronizer>();
        var repository = provider.GetRequiredService<ISettingDefinitionRecordRepository>();
        await synchronizer.SynchronizeAsync(TestContext.Current.CancellationToken);

        await Fixture.RunInUnitOfWorkAsync(async _ =>
        {
            var result = await repository.GetListAsync();

            result.Select(d => d.Name).ShouldNotContain(SettingDefinitionContributor.Setting1);
            result.Select(d => d.Name).ShouldNotContain(TestSettingDefinitionContributor.Setting2);
        });

        await Synchronizer.SynchronizeAsync(TestContext.Current.CancellationToken);

        await Fixture.RunInUnitOfWorkAsync(async _ =>
        {
            var result = await Repository.GetListAsync();

            result.Select(d => d.Name).ShouldContain(SettingDefinitionContributor.Setting1);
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