using System;
using System.Text.Json;
using System.Threading.Tasks;
using Allegory.Axiom.MultiTenancy;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Setting;

public class TenantSettingValueContributorTests : IClassFixture<IntegrationTestFixture>
{
    public TenantSettingValueContributorTests(IntegrationTestFixture fixture)
    {
        TenantContextAccessor = fixture.Service<ITenantContextAccessor>();
        Store = fixture.Service<ISettingValueStore>();
        ((MockSettingValueStore) Store).Store.Clear();

        Contributor = new TenantSettingValueContributor(Store, TenantContextAccessor);
    }

    protected ISettingValueStore Store { get; }
    protected ITenantContextAccessor TenantContextAccessor { get; }
    protected ISettingValueContributor Contributor { get; }

    [Fact]
    public void ShouldExposeCorrectProperties()
    {
        Contributor.Name.ShouldBe(ISettingValueContributor.Tenant);
        Contributor.IsEncrypted.ShouldBeTrue();
    }

    [Fact]
    public async Task ShouldReturnValueFromStoreForCurrentTenant()
    {
        var definition = new SettingDefinition("TestSetting");
        var tenant1 = new TenantContext(Guid.NewGuid(), "tenant1", "Tenant 1");
        var tenant2 = new TenantContext(Guid.NewGuid(), "tenant2", "Tenant 2");

        await Store.SetAsync(
            "TestSetting",
            new SettingValueIdentifier(ISettingValueContributor.Tenant, tenant1.Id.ToString()),
            new SettingValue(JsonSerializer.SerializeToElement("tenant-1-value")));

        await Store.SetAsync(
            "TestSetting",
            new SettingValueIdentifier(ISettingValueContributor.Tenant, tenant2.Id.ToString()),
            new SettingValue(JsonSerializer.SerializeToElement("tenant-2-value")));

        using (TenantContextAccessor.Change(tenant1))
        {
            var result = await Contributor.FindAsync(definition);
            result.ShouldNotBeNull();
            result.Get<string>().ShouldBe("tenant-1-value");
        }

        using (TenantContextAccessor.Change(tenant2))
        {
            var result = await Contributor.FindAsync(definition);
            result.ShouldNotBeNull();
            result.Get<string>().ShouldBe("tenant-2-value");
        }
    }

    [Fact]
    public async Task ShouldReturnNullWhenStoreHasNoValueForTenant()
    {
        var definition = new SettingDefinition("TestSetting");
        var tenant1 = new TenantContext(Guid.NewGuid(), "tenant1", "Tenant 1");

        TenantContextAccessor.Set(tenant1);

        var result = await Contributor.FindAsync(definition);
        result.ShouldBeNull();
    }

    [Fact]
    public async Task ShouldReturnValuesForMultipleSettings()
    {
        var definitions = new[]
        {
            new SettingDefinition("Setting1"),
            new SettingDefinition("Setting2"),
            new SettingDefinition("Setting3")
        };

        await Store.SetAsync("Setting1",
            new SettingValueIdentifier(ISettingValueContributor.Tenant, null),
            new SettingValue(JsonSerializer.SerializeToElement("value1")));
        await Store.SetAsync("Setting3",
            new SettingValueIdentifier(ISettingValueContributor.Tenant, null),
            new SettingValue(JsonSerializer.SerializeToElement("value3")));

        TenantContextAccessor.Set(current: null);
        var result = await Contributor.FindAsync(definitions);

        result.Count.ShouldBe(2);
        result["Setting1"].ShouldNotBeNull();
        result["Setting1"].Get<string>().ShouldBe("value1");
        result["Setting3"].Get<string>().ShouldBe("value3");
        result.ShouldNotContainKey("Setting2");
    }
}