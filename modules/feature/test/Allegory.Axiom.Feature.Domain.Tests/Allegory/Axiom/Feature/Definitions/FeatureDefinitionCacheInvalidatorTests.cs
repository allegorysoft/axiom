using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Hybrid;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Feature;

public class FeatureDefinitionCacheInvalidatorTests(
    IntegrationTestFixture fixture) :
    SharedIntegrationTest(fixture)
{
    protected HybridCache HybridCache => Fixture.Service<HybridCache>();
    protected IFeatureDefinitionStore Store => Fixture.Service<IFeatureDefinitionStore>();

    protected FeatureDefinitionCacheKeyNormalizer CacheKeyNormalizer =>
        Fixture.Service<FeatureDefinitionCacheKeyNormalizer>();

    protected IFeatureDefinitionRecordRepository Repository =>
        Fixture.Service<IFeatureDefinitionRecordRepository>();

    [Fact]
    public async Task ShouldInvalidateCache()
    {
        await Store.GetListAsync(); // populates cache

        var result = await HybridCache.GetOrCreateAsync(
            CacheKeyNormalizer.Key,
            static _ => ValueTask.FromResult<FeatureDefinitionCacheItem?>(null),
            new HybridCacheEntryOptions {Flags = HybridCacheEntryFlags.DisableUnderlyingData},
            cancellationToken: CancellationToken.None);
        result.ShouldNotBeNull();

        await Fixture.RunInUnitOfWorkAsync(async _ =>
        {
            await Repository.AddAsync(new FeatureDefinitionRecord("NewFeature"));
        });

        result = await HybridCache.GetOrCreateAsync(
            CacheKeyNormalizer.Key,
            static _ => ValueTask.FromResult<FeatureDefinitionCacheItem?>(null),
            new HybridCacheEntryOptions {Flags = HybridCacheEntryFlags.DisableUnderlyingData},
            cancellationToken: CancellationToken.None);
        result.ShouldBeNull();
    }
}