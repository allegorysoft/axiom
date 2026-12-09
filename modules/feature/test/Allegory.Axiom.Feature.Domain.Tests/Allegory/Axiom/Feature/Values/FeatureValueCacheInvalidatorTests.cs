using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Hybrid;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Feature;

public class FeatureValueCacheInvalidatorTests(
    IntegrationTestFixture fixture) :
    SharedIntegrationTest(fixture)
{
    protected HybridCache HybridCache => Fixture.Service<HybridCache>();
    protected IFeatureValueStore Store => Fixture.Service<IFeatureValueStore>();

    protected FeatureValueCacheKeyNormalizer CacheKeyNormalizer =>
        Fixture.Service<FeatureValueCacheKeyNormalizer>();

    protected IFeatureValueRecordRepository Repository =>
        Fixture.Service<IFeatureValueRecordRepository>();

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

        await Fixture.RunInUnitOfWorkAsync(async _ =>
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