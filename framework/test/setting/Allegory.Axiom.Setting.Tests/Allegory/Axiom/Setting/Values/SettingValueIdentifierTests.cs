using System;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Setting;

public class SettingValueIdentifierTests
{
    [Fact]
    public void ShouldCreate()
    {
        var identifier = new SettingValueIdentifier("Tenant", "tenant-123");

        identifier.Name.ShouldBe("Tenant");
        identifier.Key.ShouldBe("tenant-123");
    }

    [Fact]
    public void ShouldBeEqualWhenNameAndKeyMatch()
    {
        var id1 = new SettingValueIdentifier("Global", null);
        var id2 = new SettingValueIdentifier("Global", null);

        id1.ShouldBe(id2);
        (id1 == id2).ShouldBeTrue();
        id1.GetHashCode().ShouldBe(id2.GetHashCode());
    }

    [Fact]
    public void ShouldNotBeEqualWhenNameDiffers()
    {
        var id1 = new SettingValueIdentifier("Global", null);
        var id2 = new SettingValueIdentifier("Tenant", null);

        id1.ShouldNotBe(id2);
        (id1 != id2).ShouldBeTrue();
    }

    [Fact]
    public void ShouldNotBeEqualWhenKeyDiffers()
    {
        var id1 = new SettingValueIdentifier("Tenant", "tenant-1");
        var id2 = new SettingValueIdentifier("Tenant", "tenant-2");

        id1.ShouldNotBe(id2);
        (id1 != id2).ShouldBeTrue();
    }

    [Fact]
    public void ShouldCreateGlobalIdentifier()
    {
        var identifier = SettingValueIdentifier.Global;

        identifier.Name.ShouldBe(ISettingValueContributor.Global);
        identifier.Key.ShouldBeNull();
    }

    [Fact]
    public void ShouldCreateTenantIdentifier()
    {
        var tenantId = Guid.Parse("11111111-2222-3333-4444-555555555555");

        var identifier = SettingValueIdentifier.Tenant(tenantId);

        identifier.Name.ShouldBe(ISettingValueContributor.Tenant);
        identifier.Key.ShouldBe("11111111-2222-3333-4444-555555555555");
        identifier.ShouldBe(new SettingValueIdentifier(ISettingValueContributor.Tenant, tenantId.ToString("D")));
    }

    [Fact]
    public void ShouldCreateHostSideTenantIdentifier()
    {
        var identifier = SettingValueIdentifier.Tenant(null);

        identifier.Name.ShouldBe(ISettingValueContributor.Tenant);
        identifier.Key.ShouldBeNull();
    }

    [Fact]
    public void ShouldCreateUserIdentifier()
    {
        var identifier = SettingValueIdentifier.User("user-123");

        identifier.Name.ShouldBe(ISettingValueContributor.User);
        identifier.Key.ShouldBe("user-123");
    }
}