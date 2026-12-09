using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Allegory.Axiom.Exceptions;
using Microsoft.Extensions.Caching.Hybrid;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Feature;

public class FeatureDefinitionStoreTests(IntegrationTestFixture fixture) : IClassFixture<IntegrationTestFixture>
{
    protected HybridCache HybridCache { get; } = fixture.Service<HybridCache>();
    protected IFeatureDefinitionStore Store { get; } = fixture.Service<IFeatureDefinitionStore>();

    protected FeatureDefinitionCacheKeyNormalizer CacheKeyNormalizer { get; } =
        fixture.Service<FeatureDefinitionCacheKeyNormalizer>();

    [Fact]
    public async Task ShouldListDefinitions()
    {
        var result = await Store.GetListAsync();
        var definitions = result.Select(d => d.Name).ToList();

        definitions.ShouldContain(TestFeatureDefinitionContributor.Feature1);
        definitions.ShouldContain(TestFeatureDefinitionContributor.Feature2);
        definitions.ShouldContain(TestFeatureDefinitionContributor.Feature3);
    }

    [Fact]
    public async Task ShouldReturnDefinitionWhenExists()
    {
        var result = await Store.FindAsync(TestFeatureDefinitionContributor.Feature1);

        result.ShouldNotBeNull();
        result!.Name.ShouldBe(TestFeatureDefinitionContributor.Feature1);
        result.IsPublic.ShouldBeTrue();
    }

    [Fact]
    public async Task ShouldReturnNullWhenDefinitionNotExists()
    {
        var result = await Store.FindAsync("NonExistentFeature");

        result.ShouldBeNull();
    }

    [Fact]
    public async Task ShouldThrowWhenDefinitionNotExists()
    {
        var exception = await Should.ThrowAsync<NotFoundException>(async () =>
        {
            await Store.GetAsync("NonExistentFeature");
        });

        exception.Code.ShouldBe(FeatureExceptionCodes.DefinitionNotFound);
    }

    // Cache Behavior

    [Fact]
    public async Task ShouldCacheDefinitions()
    {
        // cache might populated by other tests
        await HybridCache.RemoveAsync(CacheKeyNormalizer.Key, CancellationToken.None);

        var result = await HybridCache.GetOrCreateAsync(
            CacheKeyNormalizer.Key,
            static _ => ValueTask.FromResult<FeatureDefinitionCacheItem?>(null),
            new HybridCacheEntryOptions {Flags = HybridCacheEntryFlags.DisableUnderlyingData},
            cancellationToken: CancellationToken.None);

        result.ShouldBeNull();

        await Store.GetListAsync(); // populates cache

        result = await HybridCache.GetOrCreateAsync(
            CacheKeyNormalizer.Key,
            static _ => ValueTask.FromResult<FeatureDefinitionCacheItem?>(null),
            new HybridCacheEntryOptions {Flags = HybridCacheEntryFlags.DisableUnderlyingData},
            cancellationToken: CancellationToken.None);

        result.ShouldNotBeNull();
    }

    [Fact]
    public async Task ShouldReturnSameInstanceFromCache()
    {
        var result1 = await Store.FindAsync(TestFeatureDefinitionContributor.Feature1);
        var result2 = await Store.FindAsync(TestFeatureDefinitionContributor.Feature1);

        result1.ShouldBeSameAs(result2);
    }
}