using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Hybrid;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Setting;

public class SettingValueStoreTests(IntegrationTestFixture fixture) : SharedIntegrationTest(fixture)
{
    protected HybridCache HybridCache => Fixture.Service<HybridCache>();
    protected ISettingValueStore Store => Fixture.Service<ISettingValueStore>();

    protected SettingValueCacheKeyNormalizer CacheKeyNormalizer =>
        Fixture.Service<SettingValueCacheKeyNormalizer>();

    [Fact]
    public async Task ShouldReturnNullWhenValueNotExists()
    {
        var result = await Store.FindAsync("NonExistentSetting", SettingValueIdentifier.Global);

        result.ShouldBeNull();
    }

    [Fact]
    public async Task ShouldReturnValueWhenExists()
    {
        const string name = "TestSettingValueStore_ReturnValue";

        await Fixture.RunInUnitOfWorkAsync(_ =>
            Store.SetAsync(name, SettingValueIdentifier.Global, SettingValue.Create("TestValue")));

        var result = await Store.FindAsync(name, SettingValueIdentifier.Global);

        result.ShouldNotBeNull();
        result.Get<string>().ShouldBe("TestValue");
    }

    [Fact]
    public async Task ShouldIsolateValuesByIdentifier()
    {
        const string name = "TestSettingValueStore_Identifier";

        var tenantIdentifier = SettingValueIdentifier.Tenant(Guid.NewGuid());

        await Fixture.RunInUnitOfWorkAsync(async _ =>
        {
            await Store.SetAsync(name, SettingValueIdentifier.Global, SettingValue.Create("Global"));
            await Store.SetAsync(name, tenantIdentifier, SettingValue.Create("Tenant"));
        });

        var globalResult = await Store.FindAsync(name, SettingValueIdentifier.Global);
        var tenantResult = await Store.FindAsync(name, tenantIdentifier);

        globalResult!.Get<string>().ShouldBe("Global");
        tenantResult!.Get<string>().ShouldBe("Tenant");
    }

    [Fact]
    public async Task ShouldReturnMultipleValues()
    {
        const string name1 = "TestSettingValueStore_Multiple1";
        const string name2 = "TestSettingValueStore_Multiple2";
        const string name3 = "TestSettingValueStore_Multiple3";

        await Fixture.RunInUnitOfWorkAsync(async _ =>
        {
            await Store.SetAsync(name1, SettingValueIdentifier.Global, SettingValue.Create("Value1"));
            await Store.SetAsync(name2, SettingValueIdentifier.Global, SettingValue.Create("Value2"));
        });

        var result = await Store.FindAsync(
            [name1, name2, name3],
            SettingValueIdentifier.Global);

        result.Count.ShouldBe(2);
        result[name1].Get<string>().ShouldBe("Value1");
        result[name2].Get<string>().ShouldBe("Value2");
        result.ShouldNotContainKey(name3);
    }

    [Fact]
    public async Task ShouldCacheValue()
    {
        const string name = "TestSettingValueStore_Cache";
        var key = CacheKeyNormalizer.Normalize(name, SettingValueIdentifier.Global);

        var cache = await HybridCache.GetOrCreateAsync(
            key,
            static _ => ValueTask.FromResult<SettingValueCacheItem?>(null),
            new HybridCacheEntryOptions {Flags = HybridCacheEntryFlags.DisableUnderlyingData},
            cancellationToken: CancellationToken.None);

        cache.ShouldBeNull();

        await Fixture.RunInUnitOfWorkAsync(async _ =>
        {
            await Store.SetAsync(name, SettingValueIdentifier.Global, SettingValue.Create(1));
        });
        await Store.FindAsync(name, SettingValueIdentifier.Global);

        cache = await HybridCache.GetOrCreateAsync(
            key,
            static _ => ValueTask.FromResult<SettingValueCacheItem?>(null),
            new HybridCacheEntryOptions {Flags = HybridCacheEntryFlags.DisableUnderlyingData},
            cancellationToken: CancellationToken.None);

        cache.ShouldNotBeNull();
        cache.Value.ShouldNotBeNull();
        cache.Value.Get<int>().ShouldBe(1);
    }

    [Fact]
    public async Task ShouldCacheNullValue()
    {
        const string name = "TestSettingValueStore_CacheNull";
        var key = CacheKeyNormalizer.Normalize(name, SettingValueIdentifier.Global);

        await Store.FindAsync(name, SettingValueIdentifier.Global);

        var cache = await HybridCache.GetOrCreateAsync(
            key,
            static _ => ValueTask.FromResult<SettingValueCacheItem?>(null),
            new HybridCacheEntryOptions {Flags = HybridCacheEntryFlags.DisableUnderlyingData},
            cancellationToken: CancellationToken.None);

        cache.ShouldNotBeNull();
        cache.Value.ShouldBeNull();
    }

    [Fact]
    public async Task ShouldReturnSameInstanceFromCache()
    {
        const string name = "TestSettingValueStore_SameInstance";

        await Fixture.RunInUnitOfWorkAsync(_ =>
            Store.SetAsync(name, SettingValueIdentifier.Global, SettingValue.Create(1)));

        var result1 = await Store.FindAsync(name, SettingValueIdentifier.Global);
        var result2 = await Store.FindAsync(name, SettingValueIdentifier.Global);

        result1.ShouldBeSameAs(result2);
    }

    [Fact]
    public async Task ShouldUpsertValue()
    {
        const string name = "TestSettingValueStore_Upsert";

        await Fixture.RunInUnitOfWorkAsync(_ =>
            Store.SetAsync(name, SettingValueIdentifier.Global, SettingValue.Create(1)));
        var result = await Store.FindAsync(name, SettingValueIdentifier.Global);
        result.ShouldNotBeNull();
        result.Get<int>().ShouldBe(1);

        await Fixture.RunInUnitOfWorkAsync(_ =>
            Store.SetAsync(name, SettingValueIdentifier.Global, SettingValue.Create(2)));
        result = await Store.FindAsync(name, SettingValueIdentifier.Global);
        result.ShouldNotBeNull();
        result.Get<int>().ShouldBe(2);
    }

    [Fact]
    public async Task ShouldRemoveValue()
    {
        const string name = "TestSettingValueStore_Remove";

        await Fixture.RunInUnitOfWorkAsync(_ =>
            Store.SetAsync(name, SettingValueIdentifier.Global, SettingValue.Create(1)));

        await Fixture.RunInUnitOfWorkAsync(_ =>
            Store.RemoveAsync(name, SettingValueIdentifier.Global));

        var result = await Store.FindAsync(name, SettingValueIdentifier.Global);

        result.ShouldBeNull();
    }
}