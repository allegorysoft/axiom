using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Hybrid;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Permission;

public class PermissionDefinitionCacheInvalidatorTests(
    IntegrationTestFixture fixture) :
    SharedIntegrationTest(fixture)
{
    protected HybridCache HybridCache => Fixture.Service<HybridCache>();
    protected IPermissionDefinitionStore Store => Fixture.Service<IPermissionDefinitionStore>();

    protected PermissionDefinitionCacheKeyNormalizer CacheKeyNormalizer =>
        Fixture.Service<PermissionDefinitionCacheKeyNormalizer>();

    protected IPermissionDefinitionRecordRepository Repository =>
        Fixture.Service<IPermissionDefinitionRecordRepository>();

    [Fact]
    public async Task ShouldInvalidateCache()
    {
        await Store.GetGroupListAsync(); // populates cache

        var result = await HybridCache.GetOrCreateAsync(
            CacheKeyNormalizer.Key,
            static _ => ValueTask.FromResult<PermissionDefinitionCacheItem?>(null),
            new HybridCacheEntryOptions { Flags = HybridCacheEntryFlags.DisableUnderlyingData },
            cancellationToken: CancellationToken.None);
        result.ShouldNotBeNull();

        await Fixture.RunInUnitOfWorkAsync(async _ =>
        {
            await Repository.AddAsync(new PermissionDefinitionRecord(
                "NewPermission",
                TestPermissionDefinitionContributor.Group1));
        });

        result = await HybridCache.GetOrCreateAsync(
            CacheKeyNormalizer.Key,
            static _ => ValueTask.FromResult<PermissionDefinitionCacheItem?>(null),
            new HybridCacheEntryOptions { Flags = HybridCacheEntryFlags.DisableUnderlyingData },
            cancellationToken: CancellationToken.None);
        result.ShouldBeNull();
    }
}