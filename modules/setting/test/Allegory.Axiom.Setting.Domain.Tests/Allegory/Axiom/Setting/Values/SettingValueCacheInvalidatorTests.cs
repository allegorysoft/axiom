using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Hybrid;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Setting;

public class SettingValueCacheInvalidatorTests(
    IntegrationTestFixture fixture) :
    SharedIntegrationTest(fixture)
{
    protected HybridCache HybridCache => Fixture.Service<HybridCache>();
    protected ISettingValueStore Store => Fixture.Service<ISettingValueStore>();

    protected SettingValueCacheKeyNormalizer CacheKeyNormalizer =>
        Fixture.Service<SettingValueCacheKeyNormalizer>();

    protected ISettingValueRecordRepository Repository =>
        Fixture.Service<ISettingValueRecordRepository>();

    [Fact]
    public async Task ShouldInvalidateCache()
    {
        const string name = "SettingValueCacheInvalidatorTest.Setting";
        var identifier = SettingValueIdentifier.Global;

        // populates cache
        await Store.FindAsync(name, identifier);

        var result = await HybridCache.GetOrCreateAsync(
            CacheKeyNormalizer.Normalize(name, identifier),
            static _ => ValueTask.FromResult<SettingValueCacheItem?>(null),
            new HybridCacheEntryOptions {Flags = HybridCacheEntryFlags.DisableUnderlyingData},
            cancellationToken: CancellationToken.None);
        result.ShouldNotBeNull();

        await Fixture.RunInUnitOfWorkAsync(async _ =>
        {
            await Repository.AddAsync(new SettingValueRecord(name, identifier, "value"));
        });

        result = await HybridCache.GetOrCreateAsync(
            CacheKeyNormalizer.Normalize(name, identifier),
            static _ => ValueTask.FromResult<SettingValueCacheItem?>(null),
            new HybridCacheEntryOptions {Flags = HybridCacheEntryFlags.DisableUnderlyingData},
            cancellationToken: CancellationToken.None);
        result.ShouldBeNull();
    }
}