using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Hybrid;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Feature;

public class FeatureValueStoreTests(IntegrationTestFixture fixture) : SharedIntegrationTest(fixture)
{
    protected HybridCache HybridCache => Fixture.Service<HybridCache>();
    protected IFeatureValueStore Store => Fixture.Service<IFeatureValueStore>();

    protected FeatureValueCacheKeyNormalizer CacheKeyNormalizer =>
        Fixture.Service<FeatureValueCacheKeyNormalizer>();

    [Fact]
    public async Task ShouldReturnNullWhenValueNotExists()
    {
        var result = await Store.FindAsync("NonExistentFeature", FeatureValueIdentifier.Tenant(null));

        result.ShouldBeNull();
    }

    [Fact]
    public async Task ShouldReturnValueWhenExists()
    {
        const string name = "TestFeatureValueStore_ReturnValue";

        await Fixture.RunInUnitOfWorkAsync(_ =>
            Store.SetAsync(name, FeatureValueIdentifier.Tenant(null), FeatureValue.Create("TestValue")));

        var result = await Store.FindAsync(name, FeatureValueIdentifier.Tenant(null));

        result.ShouldNotBeNull();
        result.Get<string>().ShouldBe("TestValue");
    }

    [Fact]
    public async Task ShouldIsolateValuesByIdentifier()
    {
        const string name = "TestFeatureValueStore_Identifier";

        var tenantIdentifier = FeatureValueIdentifier.Tenant(Guid.NewGuid());

        await Fixture.RunInUnitOfWorkAsync(async _ =>
        {
            await Store.SetAsync(name, FeatureValueIdentifier.Tenant(null), FeatureValue.Create("Host"));
            await Store.SetAsync(name, tenantIdentifier, FeatureValue.Create("Tenant"));
        });

        var hostResult = await Store.FindAsync(name, FeatureValueIdentifier.Tenant(null));
        var tenantResult = await Store.FindAsync(name, tenantIdentifier);

        hostResult!.Get<string>().ShouldBe("Host");
        tenantResult!.Get<string>().ShouldBe("Tenant");
    }

    [Fact]
    public async Task ShouldReturnMultipleValues()
    {
        const string name1 = "TestFeatureValueStore_Multiple1";
        const string name2 = "TestFeatureValueStore_Multiple2";
        const string name3 = "TestFeatureValueStore_Multiple3";

        await Fixture.RunInUnitOfWorkAsync(async _ =>
        {
            await Store.SetAsync(name1, FeatureValueIdentifier.Tenant(null), FeatureValue.Create("Value1"));
            await Store.SetAsync(name2, FeatureValueIdentifier.Tenant(null), FeatureValue.Create("Value2"));
        });

        var result = await Store.FindAsync(
            [name1, name2, name3],
            FeatureValueIdentifier.Tenant(null));

        result.Count.ShouldBe(2);
        result[name1].Get<string>().ShouldBe("Value1");
        result[name2].Get<string>().ShouldBe("Value2");
        result.ShouldNotContainKey(name3);
    }

    [Fact]
    public async Task ShouldCacheValue()
    {
        const string name = "TestFeatureValueStore_Cache";
        var key = CacheKeyNormalizer.Normalize(name, FeatureValueIdentifier.Tenant(null));

        var cache = await HybridCache.GetOrCreateAsync(
            key,
            static _ => ValueTask.FromResult<FeatureValueCacheItem?>(null),
            new HybridCacheEntryOptions {Flags = HybridCacheEntryFlags.DisableUnderlyingData},
            cancellationToken: CancellationToken.None);

        cache.ShouldBeNull();

        await Fixture.RunInUnitOfWorkAsync(async _ =>
        {
            await Store.SetAsync(name, FeatureValueIdentifier.Tenant(null), FeatureValue.Create(1));
        });

        await Store.FindAsync(name, FeatureValueIdentifier.Tenant(null));

        cache = await HybridCache.GetOrCreateAsync(
            key,
            static _ => ValueTask.FromResult<FeatureValueCacheItem?>(null),
            new HybridCacheEntryOptions {Flags = HybridCacheEntryFlags.DisableUnderlyingData},
            cancellationToken: CancellationToken.None);

        cache.ShouldNotBeNull();
        cache.Value.ShouldNotBeNull();
        cache.Value.Get<int>().ShouldBe(1);
    }

    [Fact]
    public async Task ShouldCacheNullValue()
    {
        const string name = "TestFeatureValueStore_CacheNull";
        var key = CacheKeyNormalizer.Normalize(name, FeatureValueIdentifier.Tenant(null));

        await Store.FindAsync(name, FeatureValueIdentifier.Tenant(null));

        var cache = await HybridCache.GetOrCreateAsync(
            key,
            static _ => ValueTask.FromResult<FeatureValueCacheItem?>(null),
            new HybridCacheEntryOptions {Flags = HybridCacheEntryFlags.DisableUnderlyingData},
            cancellationToken: CancellationToken.None);

        cache.ShouldNotBeNull();
        cache.Value.ShouldBeNull();
    }

    [Fact]
    public async Task ShouldReturnSameInstanceFromCache()
    {
        const string name = "TestFeatureValueStore_SameInstance";

        await Fixture.RunInUnitOfWorkAsync(_ =>
            Store.SetAsync(name, FeatureValueIdentifier.Tenant(null), FeatureValue.Create(1)));

        var result1 = await Store.FindAsync(name, FeatureValueIdentifier.Tenant(null));
        var result2 = await Store.FindAsync(name, FeatureValueIdentifier.Tenant(null));

        result1.ShouldBeSameAs(result2);
    }

    [Fact]
    public async Task ShouldUpsertValue()
    {
        const string name = "TestFeatureValueStore_Upsert";

        await Fixture.RunInUnitOfWorkAsync(_ =>
            Store.SetAsync(name, FeatureValueIdentifier.Tenant(null), FeatureValue.Create(1)));
        var result = await Store.FindAsync(name, FeatureValueIdentifier.Tenant(null));
        result.ShouldNotBeNull();
        result.Get<int>().ShouldBe(1);

        await Fixture.RunInUnitOfWorkAsync(_ =>
            Store.SetAsync(name, FeatureValueIdentifier.Tenant(null), FeatureValue.Create(2)));
        result = await Store.FindAsync(name, FeatureValueIdentifier.Tenant(null));
        result.ShouldNotBeNull();
        result.Get<int>().ShouldBe(2);
    }

    [Fact]
    public async Task ShouldRemoveValue()
    {
        const string name = "TestFeatureValueStore_Remove";

        await Fixture.RunInUnitOfWorkAsync(_ =>
            Store.SetAsync(name, FeatureValueIdentifier.Tenant(null), FeatureValue.Create(1)));

        await Fixture.RunInUnitOfWorkAsync(_ =>
            Store.RemoveAsync(name, FeatureValueIdentifier.Tenant(null)));

        var result = await Store.FindAsync(name, FeatureValueIdentifier.Tenant(null));

        result.ShouldBeNull();
    }
}