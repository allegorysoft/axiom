using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Hybrid;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Feature;

public class FeatureValueCacheInvalidatorTests(
    IntegrationTestFixture fixture) :
    IClassFixture<IntegrationTestFixture>
{
    protected HybridCache HybridCache { get; } = fixture.Service<HybridCache>();
    protected IFeatureValueStore Store { get; } = fixture.Service<IFeatureValueStore>();

    protected FeatureValueCacheKeyNormalizer CacheKeyNormalizer { get; } =
        fixture.Service<FeatureValueCacheKeyNormalizer>();

    protected IFeatureValueRecordRepository Repository { get; } =
        fixture.Service<IFeatureValueRecordRepository>();

    [Fact]
    public async Task ShouldInvalidateCache()
    {
        const string name = "FeatureValueCacheInvalidatorTest.Feature";
        var identifier = FeatureValueIdentifier.Tenant(null);

        // populates cache
        await Store.FindAsync(name, identifier);

        var result = await HybridCache.GetOrCreateAsync(
            CacheKeyNormalizer.Normalize(name, identifier),
            static _ => ValueTask.FromResult<FeatureValueCacheItem?>(null),
            new HybridCacheEntryOptions {Flags = HybridCacheEntryFlags.DisableUnderlyingData},
            cancellationToken: CancellationToken.None);
        result.ShouldNotBeNull();

        await fixture.RunInUnitOfWorkAsync(async _ =>
        {
            await Repository.AddAsync(new FeatureValueRecord(name, identifier, "value"));
        });

        result = await HybridCache.GetOrCreateAsync(
            CacheKeyNormalizer.Normalize(name, identifier),
            static _ => ValueTask.FromResult<FeatureValueCacheItem?>(null),
            new HybridCacheEntryOptions {Flags = HybridCacheEntryFlags.DisableUnderlyingData},
            cancellationToken: CancellationToken.None);
        result.ShouldBeNull();
    }
}