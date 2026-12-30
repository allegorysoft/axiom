using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Feature;

public class FeatureDefinitionSynchronizerTests(
    IntegrationTestFixture fixture) :
    SharedIntegrationTest(fixture)
{
    protected FeatureDefinitionSynchronizer Synchronizer => Fixture.Service<FeatureDefinitionSynchronizer>();

    protected IFeatureDefinitionRecordRepository Repository =>
        Fixture.Service<IFeatureDefinitionRecordRepository>();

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

        // Definitions are provided by TestFeatureDefinitionContributor
        await Synchronizer.SynchronizeAsync(TestContext.Current.CancellationToken);

        await Fixture.RunInUnitOfWorkAsync(async _ =>
        {
            var result = await Repository.GetListAsync();
            var definitions = result.Select(d => d.Name).ToList();

            definitions.ShouldContain(TestFeatureDefinitionContributor.Feature1);
            definitions.ShouldContain(TestFeatureDefinitionContributor.Feature2);
            definitions.ShouldContain(TestFeatureDefinitionContributor.Feature3);
        });
    }

    [Fact]
    public async Task ShouldReSynchronize()
    {
        var provider = await Fixture.CreateServiceProviderAsync(postConfigure: b =>
        {
            b.Services.RemoveAll<IFeatureDefinitionContributor>();
        });
        var synchronizer = provider.GetRequiredService<FeatureDefinitionSynchronizer>();
        var repository = provider.GetRequiredService<IFeatureDefinitionRecordRepository>();
        await synchronizer.SynchronizeAsync(TestContext.Current.CancellationToken);

        await Fixture.RunInUnitOfWorkAsync(async _ =>
        {
            var result = await repository.GetListAsync();

            result.Select(d => d.Name).ShouldNotContain(FeatureDefinitionContributor.Feature1);
            result.Select(d => d.Name).ShouldNotContain(TestFeatureDefinitionContributor.Feature2);
        });

        await Synchronizer.SynchronizeAsync(TestContext.Current.CancellationToken);

        await Fixture.RunInUnitOfWorkAsync(async _ =>
        {
            var result = await Repository.GetListAsync();

            result.Select(d => d.Name).ShouldContain(FeatureDefinitionContributor.Feature1);
            result.Single(d => d.Name == TestFeatureDefinitionContributor.Feature2).IsPublic.ShouldBeTrue();
        });
    }
}

file class FeatureDefinitionContributor : IFeatureDefinitionContributor
{
    public const string Feature1 = "A.Feature1";

    public void Contribute(FeatureDefinitionContext context)
    {
        context.Add(new FeatureDefinition(Feature1));
    }

    public void PostContribute(FeatureDefinitionContext context)
    {
        if (context.Definitions.TryGetValue(TestFeatureDefinitionContributor.Feature2, out var definition))
        {
            context.Definitions[TestFeatureDefinitionContributor.Feature2] = definition.Clone(isPublic: true);
        }
    }
}