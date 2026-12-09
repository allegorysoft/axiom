using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Hybrid;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Feature;

public class FeatureDefinitionCacheInvalidatorTests(
    IntegrationTestFixture fixture) :
    IClassFixture<IntegrationTestFixture>
{
    protected HybridCache HybridCache { get; } = fixture.Service<HybridCache>();
    protected IFeatureDefinitionStore Store { get; } = fixture.Service<IFeatureDefinitionStore>();

    protected FeatureDefinitionCacheKeyNormalizer CacheKeyNormalizer { get; } =
        fixture.Service<FeatureDefinitionCacheKeyNormalizer>();

    protected IFeatureDefinitionRecordRepository Repository { get; } =
        fixture.Service<IFeatureDefinitionRecordRepository>();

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

        await fixture.RunInUnitOfWorkAsync(async _ =>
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