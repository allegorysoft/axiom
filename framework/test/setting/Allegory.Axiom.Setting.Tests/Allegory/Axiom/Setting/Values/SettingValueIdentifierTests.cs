using Shouldly;
using Xunit;

namespace Allegory.Axiom.Setting.Values;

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
}