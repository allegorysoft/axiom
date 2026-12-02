using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Hybrid;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Setting;

public class SettingDefinitionCacheInvalidatorTests(
    IntegrationTestFixture fixture) :
    IClassFixture<IntegrationTestFixture>
{
    protected HybridCache HybridCache { get; } = fixture.Service<HybridCache>();
    protected ISettingDefinitionStore Store { get; } = fixture.Service<ISettingDefinitionStore>();

    protected SettingDefinitionCacheKeyNormalizer CacheKeyNormalizer { get; } =
        fixture.Service<SettingDefinitionCacheKeyNormalizer>();

    protected ISettingDefinitionRecordRepository Repository { get; } =
        fixture.Service<ISettingDefinitionRecordRepository>();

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

        await fixture.RunInUnitOfWorkAsync(async _ =>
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