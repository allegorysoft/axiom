using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Allegory.Axiom.Exceptions;
using Microsoft.Extensions.Caching.Hybrid;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Setting;

public class SettingDefinitionStoreTests(IntegrationTestFixture fixture) : IClassFixture<IntegrationTestFixture>
{
    protected HybridCache HybridCache { get; } = fixture.Service<HybridCache>();
    protected ISettingDefinitionStore Store { get; } = fixture.Service<ISettingDefinitionStore>();

    protected SettingDefinitionCacheKeyNormalizer CacheKeyNormalizer { get; } =
        fixture.Service<SettingDefinitionCacheKeyNormalizer>();

    [Fact]
    public async Task ShouldListDefinitions()
    {
        var result = await Store.GetListAsync();
        var definitions = result.Select(d => d.Name).ToList();

        definitions.ShouldContain(TestSettingDefinitionContributor.Setting1);
        definitions.ShouldContain(TestSettingDefinitionContributor.Setting2);
        definitions.ShouldContain(TestSettingDefinitionContributor.Setting3);
    }

    [Fact]
    public async Task ShouldReturnDefinitionWhenExists()
    {
        var result = await Store.FindAsync(TestSettingDefinitionContributor.Setting1);

        result.ShouldNotBeNull();
        result!.Name.ShouldBe(TestSettingDefinitionContributor.Setting1);
        result.IsPublic.ShouldBeTrue();
    }

    [Fact]
    public async Task ShouldReturnNullWhenDefinitionNotExists()
    {
        var result = await Store.FindAsync("NonExistentSetting");

        result.ShouldBeNull();
    }

    [Fact]
    public async Task ShouldThrowWhenDefinitionNotExists()
    {
        var exception = await Should.ThrowAsync<NotFoundException>(async () =>
        {
            await Store.GetAsync("NonExistentSetting");
        });

        exception.Code.ShouldBe(SettingExceptionCodes.DefinitionNotFound);
    }

    // Cache Behavior

    [Fact]
    public async Task ShouldCacheDefinitions()
    {
        // cache might populated by other tests
        await HybridCache.RemoveAsync(CacheKeyNormalizer.Key, CancellationToken.None);

        var result = await HybridCache.GetOrCreateAsync(
            CacheKeyNormalizer.Key,
            static _ => ValueTask.FromResult<SettingDefinitionCacheItem?>(null),
            new HybridCacheEntryOptions {Flags = HybridCacheEntryFlags.DisableUnderlyingData},
            cancellationToken: CancellationToken.None);

        result.ShouldBeNull();

        await Store.GetListAsync(); // populates cache

        result = await HybridCache.GetOrCreateAsync(
            CacheKeyNormalizer.Key,
            static _ => ValueTask.FromResult<SettingDefinitionCacheItem?>(null),
            new HybridCacheEntryOptions {Flags = HybridCacheEntryFlags.DisableUnderlyingData},
            cancellationToken: CancellationToken.None);

        result.ShouldNotBeNull();
    }

    [Fact]
    public async Task ShouldReturnSameInstanceFromCache()
    {
        var result1 = await Store.FindAsync(TestSettingDefinitionContributor.Setting1);
        var result2 = await Store.FindAsync(TestSettingDefinitionContributor.Setting1);

        result1.ShouldBeSameAs(result2);
    }
}