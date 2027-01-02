using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Allegory.Axiom.Exceptions;
using Microsoft.Extensions.Caching.Hybrid;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Permission;

public class PermissionDefinitionStoreTests(
    IntegrationTestFixture fixture) :
    SharedIntegrationTest(fixture)
{
    protected HybridCache HybridCache => Fixture.Service<HybridCache>();
    protected IPermissionDefinitionStore Store => Fixture.Service<IPermissionDefinitionStore>();

    protected PermissionDefinitionCacheKeyNormalizer CacheKeyNormalizer =>
        Fixture.Service<PermissionDefinitionCacheKeyNormalizer>();

    [Fact]
    public async Task ShouldListGroups()
    {
        var result = await Store.GetGroupListAsync();
        var groups = result.Select(g => g.Name).ToList();

        groups.ShouldContain(TestPermissionDefinitionContributor.Group1);
        groups.ShouldContain(TestPermissionDefinitionContributor.Group2);
    }

    [Fact]
    public async Task ShouldListPermissions()
    {
        var result = await Store.GetPermissionListAsync();
        var permissions = result.Select(p => p.Name).ToList();

        permissions.ShouldContain(TestPermissionDefinitionContributor.Read);
        permissions.ShouldContain(TestPermissionDefinitionContributor.ReadChild);
        permissions.ShouldContain(TestPermissionDefinitionContributor.Legacy);
        permissions.ShouldContain(TestPermissionDefinitionContributor.Write);
    }

    [Fact]
    public async Task ShouldReturnGroupWhenExists()
    {
        var result = await Store.FindGroupAsync(TestPermissionDefinitionContributor.Group1);

        result.ShouldNotBeNull();
        result!.Name.ShouldBe(TestPermissionDefinitionContributor.Group1);
        result.Permissions.Select(p => p.Name).ShouldContain(TestPermissionDefinitionContributor.Read);
        result.Permissions.Select(p => p.Name).ShouldContain(TestPermissionDefinitionContributor.Legacy);
    }

    [Fact]
    public async Task ShouldReturnPermissionWhenExists()
    {
        var result = await Store.FindPermissionAsync(TestPermissionDefinitionContributor.ReadChild);

        result.ShouldNotBeNull();
        result.Name.ShouldBe(TestPermissionDefinitionContributor.ReadChild);
        result.Group.Name.ShouldBe(TestPermissionDefinitionContributor.Group1);
        result.Parent.ShouldNotBeNull();
        result.Parent.Name.ShouldBe(TestPermissionDefinitionContributor.Read);
    }

    [Fact]
    public async Task ShouldReturnNullWhenGroupNotExists()
    {
        var result = await Store.FindGroupAsync("NonExistentGroup");

        result.ShouldBeNull();
    }

    [Fact]
    public async Task ShouldReturnNullWhenPermissionNotExists()
    {
        var result = await Store.FindPermissionAsync("NonExistentPermission");

        result.ShouldBeNull();
    }

    [Fact]
    public async Task ShouldThrowWhenGroupDefinitionNotExists()
    {
        var exception = await Should.ThrowAsync<NotFoundException>(async () =>
        {
            await Store.GetGroupAsync("NonExistentGroup");
        });

        exception.Code.ShouldBe(PermissionExceptionCodes.GroupDefinitionNotFound);
    }

    [Fact]
    public async Task ShouldThrowWhenPermissionDefinitionNotExists()
    {
        var exception = await Should.ThrowAsync<NotFoundException>(async () =>
        {
            await Store.GetPermissionAsync("NonExistentPermission");
        });

        exception.Code.ShouldBe(PermissionExceptionCodes.DefinitionNotFound);
    }

    // Cache Behavior

    [Fact]
    public async Task ShouldCacheDefinitions()
    {
        // cache might populated by other tests
        await HybridCache.RemoveAsync(CacheKeyNormalizer.Key, CancellationToken.None);

        var result = await HybridCache.GetOrCreateAsync(
            CacheKeyNormalizer.Key,
            static _ => ValueTask.FromResult<PermissionDefinitionCacheItem?>(null),
            new HybridCacheEntryOptions { Flags = HybridCacheEntryFlags.DisableUnderlyingData },
            cancellationToken: CancellationToken.None);

        result.ShouldBeNull();

        await Store.GetGroupListAsync(); // populates cache

        result = await HybridCache.GetOrCreateAsync(
            CacheKeyNormalizer.Key,
            static _ => ValueTask.FromResult<PermissionDefinitionCacheItem?>(null),
            new HybridCacheEntryOptions { Flags = HybridCacheEntryFlags.DisableUnderlyingData },
            cancellationToken: CancellationToken.None);

        result.ShouldNotBeNull();
    }

    [Fact]
    public async Task ShouldReturnSameInstanceFromCache()
    {
        var result1 = await Store.FindPermissionAsync(TestPermissionDefinitionContributor.Read);
        var result2 = await Store.FindPermissionAsync(TestPermissionDefinitionContributor.Read);

        result1.ShouldBeSameAs(result2);
    }
}