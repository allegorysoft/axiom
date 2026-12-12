using System;
using System.Threading.Tasks;
using Allegory.Axiom.MultiTenancy;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Feature;

public class TenantFeatureValueContributorTests : SharedIntegrationTest
{
    public TenantFeatureValueContributorTests(IntegrationTestFixture fixture) : base(fixture)
    {
        TenantContextAccessor = fixture.Service<ITenantContextAccessor>();
        Store = fixture.Service<IFeatureValueStore>();
        ((MockFeatureValueStore) Store).Store.Clear();

        Contributor = new TenantFeatureValueContributor(Store, TenantContextAccessor);
    }

    protected IFeatureValueStore Store { get; }
    protected ITenantContextAccessor TenantContextAccessor { get; }
    protected IFeatureValueContributor Contributor { get; }

    [Fact]
    public void ShouldExposeCorrectProperties()
    {
        Contributor.Name.ShouldBe(IFeatureValueContributor.Tenant);
    }

    [Fact]
    public async Task ShouldReturnValueFromStoreForCurrentTenant()
    {
        var definition = new FeatureDefinition("TestFeature");
        var tenant1 = new TenantContext(Guid.NewGuid(), "tenant1", "Tenant 1");
        var tenant2 = new TenantContext(Guid.NewGuid(), "tenant2", "Tenant 2");

        await Store.SetAsync(
            "TestFeature",
            FeatureValueIdentifier.Tenant(tenant1.Id),
            FeatureValue.Create("tenant-1-value"));
        await Store.SetAsync(
            "TestFeature",
            FeatureValueIdentifier.Tenant(tenant2.Id),
            FeatureValue.Create("tenant-2-value"));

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
        var definition = new FeatureDefinition("TestFeature");
        var tenant = new TenantContext(Guid.NewGuid(), "tenant1", "Tenant 1");

        TenantContextAccessor.Set(tenant);

        var result = await Contributor.FindAsync(definition);

        result.ShouldBeNull();
    }

    [Fact]
    public async Task ShouldReturnValuesForMultipleFeatures()
    {
        var definitions = new[]
        {
            new FeatureDefinition("Feature1"),
            new FeatureDefinition("Feature2"),
            new FeatureDefinition("Feature3")
        };

        var tenant = new TenantContext(Guid.NewGuid(), "tenant1", "Tenant 1");
        var identifier = FeatureValueIdentifier.Tenant(tenant.Id);

        await Store.SetAsync("Feature1", identifier, FeatureValue.Create("value1"));
        await Store.SetAsync("Feature3", identifier, FeatureValue.Create("value3"));

        TenantContextAccessor.Set(tenant);
        var result = await Contributor.FindAsync(definitions);

        result.Count.ShouldBe(2);
        result["Feature1"].Get<string>().ShouldBe("value1");
        result["Feature3"].Get<string>().ShouldBe("value3");
        result.ShouldNotContainKey("Feature2");
    }

    [Fact]
    public async Task ShouldReturnValueForSpecifiedIdentifier()
    {
        var definition = new FeatureDefinition("TestFeature");
        var tenant1 = new TenantContext(Guid.NewGuid(), "tenant1", "Tenant 1");
        var tenant2 = new TenantContext(Guid.NewGuid(), "tenant2", "Tenant 2");

        await Store.SetAsync(
            "TestFeature",
            FeatureValueIdentifier.Tenant(tenant1.Id),
            FeatureValue.Create("tenant-1-value"));

        await Store.SetAsync(
            "TestFeature",
            FeatureValueIdentifier.Tenant(tenant2.Id),
            FeatureValue.Create("tenant-2-value"));

        // Ambient tenant context must not affect the explicitly requested tenant
        TenantContextAccessor.Set(tenant2);

        var result = await Contributor.FindAsync(definition, FeatureValueIdentifier.Tenant(tenant1.Id));

        result.ShouldNotBeNull();
        result.Get<string>().ShouldBe("tenant-1-value");
    }

    [Fact]
    public async Task ShouldReturnHostSideValue()
    {
        var definition = new FeatureDefinition("TestFeature");

        await Store.SetAsync(
            "TestFeature",
            FeatureValueIdentifier.Tenant(null),
            FeatureValue.Create("host-side-value"));

        var result = await Contributor.FindAsync(
            definition,
            new FeatureValueIdentifier(IFeatureValueContributor.Tenant, null));

        result.ShouldNotBeNull();
        result.Get<string>().ShouldBe("host-side-value");
        FeatureValueIdentifier.Tenant(null).IsHostSide.ShouldBeTrue();
    }

    [Fact]
    public async Task ShouldReturnNullWhenIdentifierIsNotTenant()
    {
        var definition = new FeatureDefinition("TestFeature");

        await Store.SetAsync(
            "TestFeature",
            FeatureValueIdentifier.Tenant(Guid.NewGuid()),
            FeatureValue.Create("tenant-value"));

        (await Contributor.FindAsync(
            definition,
            FeatureValueIdentifier.FeatureSet(Guid.NewGuid()))).ShouldBeNull();
    }

    [Fact]
    public async Task ShouldReturnValuesForMultipleFeaturesWithIdentifier()
    {
        var definitions = new[]
        {
            new FeatureDefinition("Feature1"),
            new FeatureDefinition("Feature2"),
            new FeatureDefinition("Feature3")
        };

        var tenant = new TenantContext(Guid.NewGuid(), "tenant1", "Tenant 1");
        var identifier = FeatureValueIdentifier.Tenant(tenant.Id);

        await Store.SetAsync("Feature1", identifier, FeatureValue.Create("value1"));
        await Store.SetAsync("Feature3", identifier, FeatureValue.Create("value3"));

        var result = await Contributor.FindAsync(definitions, identifier);

        result.Count.ShouldBe(2);
        result["Feature1"].Get<string>().ShouldBe("value1");
        result["Feature3"].Get<string>().ShouldBe("value3");
        result.ShouldNotContainKey("Feature2");
    }

    [Fact]
    public async Task ShouldReturnEmptyForMultipleFeaturesWhenIdentifierIsNotTenant()
    {
        var definitions = new[]
        {
            new FeatureDefinition("Feature1"),
            new FeatureDefinition("Feature2")
        };

        var tenant = new TenantContext(Guid.NewGuid(), "tenant1", "Tenant 1");
        await Store.SetAsync(
            "Feature1",
            FeatureValueIdentifier.Tenant(tenant.Id),
            FeatureValue.Create("value1"));

        var result = await Contributor.FindAsync(
            definitions,
            FeatureValueIdentifier.FeatureSet(Guid.NewGuid()));

        result.ShouldBeEmpty();
    }
}
