using System;
using System.Threading.Tasks;
using Allegory.Axiom.MultiTenancy;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Setting;

public class TenantSettingValueContributorTests : SharedIntegrationTest
{
    public TenantSettingValueContributorTests(IntegrationTestFixture fixture) : base(fixture)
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
            SettingValueIdentifier.Tenant(tenant1.Id),
            SettingValue.Create("tenant-1-value"));
        await Store.SetAsync(
            "TestSetting",
            SettingValueIdentifier.Tenant(tenant2.Id),
            SettingValue.Create("tenant-2-value"));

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
        var tenant = new TenantContext(Guid.NewGuid(), "tenant1", "Tenant 1");

        TenantContextAccessor.Set(tenant);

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

        var tenant = new TenantContext(Guid.NewGuid(), "tenant1", "Tenant 1");
        var identifier = SettingValueIdentifier.Tenant(tenant.Id);

        await Store.SetAsync("Setting1", identifier, SettingValue.Create("value1"));
        await Store.SetAsync("Setting3", identifier, SettingValue.Create("value3"));

        TenantContextAccessor.Set(tenant);
        var result = await Contributor.FindAsync(definitions);

        result.Count.ShouldBe(2);
        result["Setting1"].Get<string>().ShouldBe("value1");
        result["Setting3"].Get<string>().ShouldBe("value3");
        result.ShouldNotContainKey("Setting2");
    }

    [Fact]
    public async Task ShouldReturnValueForSpecifiedIdentifier()
    {
        var definition = new SettingDefinition("TestSetting");
        var tenant1 = new TenantContext(Guid.NewGuid(), "tenant1", "Tenant 1");
        var tenant2 = new TenantContext(Guid.NewGuid(), "tenant2", "Tenant 2");

        await Store.SetAsync(
            "TestSetting",
            SettingValueIdentifier.Tenant(tenant1.Id),
            SettingValue.Create("tenant-1-value"));

        await Store.SetAsync(
            "TestSetting",
            SettingValueIdentifier.Tenant(tenant2.Id),
            SettingValue.Create("tenant-2-value"));

        // Ambient tenant context must not affect the explicitly requested tenant
        TenantContextAccessor.Set(tenant2);

        var result = await Contributor.FindAsync(definition, SettingValueIdentifier.Tenant(tenant1.Id));

        result.ShouldNotBeNull();
        result.Get<string>().ShouldBe("tenant-1-value");
    }

    [Fact]
    public async Task ShouldReturnHostSideValue()
    {
        var definition = new SettingDefinition("TestSetting");

        await Store.SetAsync(
            "TestSetting",
            SettingValueIdentifier.Tenant(null),
            SettingValue.Create("no-tenant-value"));
        
        var result = await Contributor.FindAsync(
            definition,
            SettingValueIdentifier.Tenant(null));

        result.ShouldNotBeNull();
        result.Get<string>().ShouldBe("no-tenant-value");
    }

    [Fact]
    public async Task ShouldReturnNullWhenIdentifierIsNotTenant()
    {
        var definition = new SettingDefinition("TestSetting");

        await Store.SetAsync(
            "TestSetting",
            SettingValueIdentifier.User("user-123"),
            SettingValue.Create("user-value"));

        await Store.SetAsync(
            "TestSetting",
            SettingValueIdentifier.Global,
            SettingValue.Create("global-value"));

        (await Contributor.FindAsync(definition, SettingValueIdentifier.User("user-123"))).ShouldBeNull();
        (await Contributor.FindAsync(definition, SettingValueIdentifier.Global)).ShouldBeNull();
    }

    [Fact]
    public async Task ShouldReturnValuesForMultipleSettingsWithIdentifier()
    {
        var definitions = new[]
        {
            new SettingDefinition("Setting1"),
            new SettingDefinition("Setting2"),
            new SettingDefinition("Setting3")
        };

        var tenant = new TenantContext(Guid.NewGuid(), "tenant1", "Tenant 1");
        var identifier = SettingValueIdentifier.Tenant(tenant.Id);

        await Store.SetAsync("Setting1", identifier, SettingValue.Create("value1"));
        await Store.SetAsync("Setting3", identifier, SettingValue.Create("value3"));

        var result = await Contributor.FindAsync(definitions, identifier);

        result.Count.ShouldBe(2);
        result["Setting1"].Get<string>().ShouldBe("value1");
        result["Setting3"].Get<string>().ShouldBe("value3");
        result.ShouldNotContainKey("Setting2");
    }

    [Fact]
    public async Task ShouldReturnEmptyForMultipleSettingsWhenIdentifierIsNotTenant()
    {
        var definitions = new[]
        {
            new SettingDefinition("Setting1"),
            new SettingDefinition("Setting2")
        };

        var tenant = new TenantContext(Guid.NewGuid(), "tenant1", "Tenant 1");
        await Store.SetAsync(
            "Setting1",
            SettingValueIdentifier.Tenant(tenant.Id),
            SettingValue.Create("value1"));

        var result = await Contributor.FindAsync(definitions, SettingValueIdentifier.User("user-123"));

        result.ShouldBeEmpty();
    }
}