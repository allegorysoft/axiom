using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Hybrid;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Setting;

public class SettingDefinitionCacheInvalidatorTests(
    IntegrationTestFixture fixture) :
    SharedIntegrationTest(fixture)
{
    protected HybridCache HybridCache => Fixture.Service<HybridCache>();
    protected ISettingDefinitionStore Store => Fixture.Service<ISettingDefinitionStore>();

    protected SettingDefinitionCacheKeyNormalizer CacheKeyNormalizer =>
        Fixture.Service<SettingDefinitionCacheKeyNormalizer>();

    protected ISettingDefinitionRecordRepository Repository =>
        Fixture.Service<ISettingDefinitionRecordRepository>();

    [Fact]
    public async Task ShouldInvalidateCache()
    {
        await Store.GetListAsync(); // populates cache

        var result = await HybridCache.GetOrCreateAsync(
            CacheKeyNormalizer.Key,
            static _ => ValueTask.FromResult<SettingDefinitionCacheItem?>(null),
            new HybridCacheEntryOptions {Flags = HybridCacheEntryFlags.DisableUnderlyingData},
            cancellationToken: CancellationToken.None);
        result.ShouldNotBeNull();

        await Fixture.RunInUnitOfWorkAsync(async _ =>
        {
            await Repository.AddAsync(new SettingDefinitionRecord("NewSetting"));
        });

        result = await HybridCache.GetOrCreateAsync(
            CacheKeyNormalizer.Key,
            static _ => ValueTask.FromResult<SettingDefinitionCacheItem?>(null),
            new HybridCacheEntryOptions {Flags = HybridCacheEntryFlags.DisableUnderlyingData},
            cancellationToken: CancellationToken.None);
        result.ShouldBeNull();
    }
}