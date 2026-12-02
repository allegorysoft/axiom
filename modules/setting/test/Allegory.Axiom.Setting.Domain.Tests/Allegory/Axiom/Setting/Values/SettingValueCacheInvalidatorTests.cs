using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Hybrid;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Setting;

public class SettingValueCacheInvalidatorTests(
    IntegrationTestFixture fixture) :
    IClassFixture<IntegrationTestFixture>
{
    protected HybridCache HybridCache { get; } = fixture.Service<HybridCache>();
    protected ISettingValueStore Store { get; } = fixture.Service<ISettingValueStore>();

    protected SettingValueCacheKeyNormalizer CacheKeyNormalizer { get; } =
        fixture.Service<SettingValueCacheKeyNormalizer>();

    protected ISettingValueRecordRepository Repository { get; } =
        fixture.Service<ISettingValueRecordRepository>();

    [Fact]
    public async Task ShouldInvalidateCache()
    {
        const string name = "SettingValueCacheInvalidatorTest.Setting";
        var identifier = new SettingValueIdentifier(ISettingValueContributor.Global, null);
        new SettingValue(JsonElement.Parse("1"));
        // populates cache
        await Store.FindAsync(name, identifier);

        var result = await HybridCache.GetOrCreateAsync(
            CacheKeyNormalizer.Normalize(name, identifier),
            static _ => ValueTask.FromResult<SettingValueCacheItem?>(null),
            new HybridCacheEntryOptions {Flags = HybridCacheEntryFlags.DisableUnderlyingData},
            cancellationToken: CancellationToken.None);
        result.ShouldNotBeNull();

        await fixture.RunInUnitOfWorkAsync(async _ =>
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