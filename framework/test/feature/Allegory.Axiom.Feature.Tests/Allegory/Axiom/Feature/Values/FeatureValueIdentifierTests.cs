using System;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Feature;

public class FeatureValueIdentifierTests
{
    [Fact]
    public void ShouldCreate()
    {
        var identifier = new FeatureValueIdentifier("Tenant", "tenant-123");

        identifier.Name.ShouldBe("Tenant");
        identifier.Key.ShouldBe("tenant-123");
    }

    [Fact]
    public void ShouldBeEqualWhenNameAndKeyMatch()
    {
        var id1 = new FeatureValueIdentifier("T", null);
        var id2 = new FeatureValueIdentifier("T", null);

        id1.ShouldBe(id2);
        (id1 == id2).ShouldBeTrue();
        id1.GetHashCode().ShouldBe(id2.GetHashCode());
    }

    [Fact]
    public void ShouldNotBeEqualWhenNameDiffers()
    {
        var id1 = new FeatureValueIdentifier("FeatureSet", null);
        var id2 = new FeatureValueIdentifier("Tenant", null);

        id1.ShouldNotBe(id2);
        (id1 != id2).ShouldBeTrue();
    }

    [Fact]
    public void ShouldNotBeEqualWhenKeyDiffers()
    {
        var id1 = new FeatureValueIdentifier("Tenant", "tenant-1");
        var id2 = new FeatureValueIdentifier("Tenant", "tenant-2");

        id1.ShouldNotBe(id2);
        (id1 != id2).ShouldBeTrue();
    }

    [Fact]
    public void ShouldCreateTenantIdentifier()
    {
        var tenantId = Guid.Parse("11111111-2222-3333-4444-555555555555");

        var identifier = FeatureValueIdentifier.Tenant(tenantId);

        identifier.Name.ShouldBe(IFeatureValueContributor.Tenant);
        identifier.Key.ShouldBe("11111111-2222-3333-4444-555555555555");
        identifier.ShouldBe(new FeatureValueIdentifier(IFeatureValueContributor.Tenant, tenantId.ToString("D")));
        identifier.IsHostSide.ShouldBeFalse();
    }

    [Fact]
    public void ShouldCreateHostSideTenantIdentifier()
    {
        var identifier = FeatureValueIdentifier.Tenant(null);

        identifier.Name.ShouldBe(IFeatureValueContributor.Tenant);
        identifier.Key.ShouldBeNull();
        identifier.IsHostSide.ShouldBeTrue();
    }

    [Fact]
    public void ShouldCreateFeatureSetIdentifier()
    {
        var featureSetId = Guid.Parse("11111111-2222-3333-4444-555555555555");

        var identifier = FeatureValueIdentifier.FeatureSet(featureSetId);

        identifier.Name.ShouldBe(IFeatureValueContributor.FeatureSet);
        identifier.Key.ShouldBe("11111111-2222-3333-4444-555555555555");
        identifier.IsHostSide.ShouldBeFalse();
    }
}