using System;
using System.Threading.Tasks;
using Allegory.Axiom.MultiTenancy;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Feature;

public class FeatureSetFeatureValueContributorTests : SharedIntegrationTest
{
    private static readonly DateTime Current = new(2026, 1, 15, 12, 0, 0, DateTimeKind.Utc);

    public FeatureSetFeatureValueContributorTests(IntegrationTestFixture fixture) : base(fixture)
    {
        TenantContextAccessor = fixture.Service<ITenantContextAccessor>();
        Store = fixture.Service<IFeatureValueStore>();
        ((MockFeatureValueStore) Store).Store.Clear();

        FeatureSetStore = new MockFeatureSetStore();
        Contributor = new FeatureSetFeatureValueContributor(
            Store,
            TenantContextAccessor,
            FeatureSetStore,
            new TestTimeProvider(new DateTimeOffset(Current, TimeSpan.Zero)));
    }

    protected IFeatureValueStore Store { get; }
    protected IFeatureSetStore FeatureSetStore { get; }
    protected ITenantContextAccessor TenantContextAccessor { get; }
    protected IFeatureValueContributor Contributor { get; }

    [Fact]
    public void ShouldExposeCorrectProperties()
    {
        Contributor.Name.ShouldBe(IFeatureValueContributor.FeatureSet);
    }

    // FindAsync (ambient tenant)

    [Fact]
    public async Task ShouldReturnValueFromStoreForFeatureSetOfCurrentTenant()
    {
        var definition = new FeatureDefinition("TestFeature");
        var tenant1 = new TenantContext(Guid.NewGuid(), "tenant1", "Tenant 1");
        var tenant2 = new TenantContext(Guid.NewGuid(), "tenant2", "Tenant 2");
        var featureSetId1 = Guid.NewGuid();
        var featureSetId2 = Guid.NewGuid();

        await AssignAsync(tenant1.Id, featureSetId1);
        await AssignAsync(tenant2.Id, featureSetId2);

        await Store.SetAsync(
            "TestFeature",
            FeatureValueIdentifier.FeatureSet(featureSetId1),
            FeatureValue.Create("set-1-value"));
        await Store.SetAsync(
            "TestFeature",
            FeatureValueIdentifier.FeatureSet(featureSetId2),
            FeatureValue.Create("set-2-value"));

        using (TenantContextAccessor.Change(tenant1))
        {
            var result = await Contributor.FindAsync(definition);

            result.ShouldNotBeNull();
            result.Get<string>().ShouldBe("set-1-value");
        }

        using (TenantContextAccessor.Change(tenant2))
        {
            var result = await Contributor.FindAsync(definition);

            result.ShouldNotBeNull();
            result.Get<string>().ShouldBe("set-2-value");
        }
    }

    [Fact]
    public async Task ShouldReturnNullWhenNoTenantInContext()
    {
        var definition = new FeatureDefinition("TestFeature");
        var featureSetId = Guid.NewGuid();

        await Store.SetAsync(
            "TestFeature",
            FeatureValueIdentifier.FeatureSet(featureSetId),
            FeatureValue.Create("featureset-value"));

        using (TenantContextAccessor.Change())
        {
            (await Contributor.FindAsync(definition)).ShouldBeNull();
        }
    }

    [Fact]
    public async Task ShouldReturnNullWhenTenantHasNoAssignment()
    {
        var definition = new FeatureDefinition("TestFeature");
        var tenant = new TenantContext(Guid.NewGuid(), "tenant1", "Tenant 1");

        await Store.SetAsync(
            "TestFeature",
            FeatureValueIdentifier.FeatureSet(Guid.NewGuid()),
            FeatureValue.Create("featureset-value"));

        TenantContextAccessor.Set(tenant);

        (await Contributor.FindAsync(definition)).ShouldBeNull();
    }

    [Fact]
    public async Task ShouldReturnNullWhenAssignmentHasNotStartedYet()
    {
        var definition = new FeatureDefinition("TestFeature");
        var tenant = new TenantContext(Guid.NewGuid(), "tenant1", "Tenant 1");
        var featureSetId = Guid.NewGuid();

        await AssignAsync(tenant.Id, featureSetId, Current.AddDays(1), Current.AddDays(2));

        await Store.SetAsync(
            "TestFeature",
            FeatureValueIdentifier.FeatureSet(featureSetId),
            FeatureValue.Create("featureset-value"));

        TenantContextAccessor.Set(tenant);

        (await Contributor.FindAsync(definition)).ShouldBeNull();
    }

    [Fact]
    public async Task ShouldReturnNullWhenAssignmentHasExpired()
    {
        var definition = new FeatureDefinition("TestFeature");
        var tenant = new TenantContext(Guid.NewGuid(), "tenant1", "Tenant 1");
        var featureSetId = Guid.NewGuid();

        await AssignAsync(tenant.Id, featureSetId, Current.AddDays(-2), Current.AddDays(-1));

        await Store.SetAsync(
            "TestFeature",
            FeatureValueIdentifier.FeatureSet(featureSetId),
            FeatureValue.Create("featureset-value"));

        TenantContextAccessor.Set(tenant);

        (await Contributor.FindAsync(definition)).ShouldBeNull();
    }

    [Fact]
    public async Task ShouldReturnNullWhenAssignmentEndsExactlyNow()
    {
        var definition = new FeatureDefinition("TestFeature");
        var tenant = new TenantContext(Guid.NewGuid(), "tenant1", "Tenant 1");
        var featureSetId = Guid.NewGuid();

        await AssignAsync(tenant.Id, featureSetId, Current.AddDays(-1), Current);

        await Store.SetAsync(
            "TestFeature",
            FeatureValueIdentifier.FeatureSet(featureSetId),
            FeatureValue.Create("featureset-value"));

        TenantContextAccessor.Set(tenant);

        (await Contributor.FindAsync(definition)).ShouldBeNull();
    }

    [Fact]
    public async Task ShouldReturnValueWhenAssignmentStartsExactlyNow()
    {
        var definition = new FeatureDefinition("TestFeature");
        var tenant = new TenantContext(Guid.NewGuid(), "tenant1", "Tenant 1");
        var featureSetId = Guid.NewGuid();

        await AssignAsync(tenant.Id, featureSetId, Current);

        await Store.SetAsync(
            "TestFeature",
            FeatureValueIdentifier.FeatureSet(featureSetId),
            FeatureValue.Create("featureset-value"));

        TenantContextAccessor.Set(tenant);

        var result = await Contributor.FindAsync(definition);

        result.ShouldNotBeNull();
        result.Get<string>().ShouldBe("featureset-value");
    }

    [Fact]
    public async Task ShouldReturnNullWhenFeatureSetHasNoValue()
    {
        var definition = new FeatureDefinition("TestFeature");
        var tenant = new TenantContext(Guid.NewGuid(), "tenant1", "Tenant 1");

        await AssignAsync(tenant.Id, Guid.NewGuid());

        TenantContextAccessor.Set(tenant);

        (await Contributor.FindAsync(definition)).ShouldBeNull();
    }

    // FindAsync (multiple, ambient tenant)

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
        var featureSetId = Guid.NewGuid();

        await AssignAsync(tenant.Id, featureSetId);

        var identifier = FeatureValueIdentifier.FeatureSet(featureSetId);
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
    public async Task ShouldReturnEmptyForMultipleFeaturesWhenTenantHasNoAssignment()
    {
        var definitions = new[]
        {
            new FeatureDefinition("Feature1"),
            new FeatureDefinition("Feature2")
        };
        var tenant = new TenantContext(Guid.NewGuid(), "tenant1", "Tenant 1");
        var featureSetId = Guid.NewGuid();

        await Store.SetAsync(
            "Feature1",
            FeatureValueIdentifier.FeatureSet(featureSetId),
            FeatureValue.Create("value1"));

        TenantContextAccessor.Set(tenant);

        (await Contributor.FindAsync(definitions)).ShouldBeEmpty();
    }

    // FindAsync (identifier)

    [Fact]
    public async Task ShouldReturnValueForSpecifiedFeatureSetIdentifier()
    {
        var definition = new FeatureDefinition("TestFeature");
        var featureSetId = Guid.NewGuid();
        var tenant = new TenantContext(Guid.NewGuid(), "tenant1", "Tenant 1");

        await Store.SetAsync(
            "TestFeature",
            FeatureValueIdentifier.FeatureSet(featureSetId),
            FeatureValue.Create("featureset-value"));

        await Store.SetAsync(
            "TestFeature",
            FeatureValueIdentifier.Tenant(tenant.Id),
            FeatureValue.Create("tenant-value"));

        // Ambient tenant must not affect the explicitly requested feature set
        TenantContextAccessor.Set(tenant);

        var result = await Contributor.FindAsync(
            definition,
            FeatureValueIdentifier.FeatureSet(featureSetId));

        result.ShouldNotBeNull();
        result.Get<string>().ShouldBe("featureset-value");
    }

    [Fact]
    public async Task ShouldThrowWhenFeatureSetIdentifierKeyIsNotGuid()
    {
        var definition = new FeatureDefinition("TestFeature");

        await Should.ThrowAsync<FormatException>(async () =>
        {
            await Contributor.FindAsync(
                definition,
                new FeatureValueIdentifier(IFeatureValueContributor.FeatureSet, "not-a-guid"));
        });
    }

    [Fact]
    public async Task ShouldReturnValueForSpecifiedTenantIdentifier()
    {
        var definition = new FeatureDefinition("TestFeature");
        var tenant = new TenantContext(Guid.NewGuid(), "tenant1", "Tenant 1");
        var tenant2 = new TenantContext(Guid.NewGuid(), "other", "Other");
        var featureSetId = Guid.NewGuid();

        await AssignAsync(tenant.Id, featureSetId);

        await Store.SetAsync(
            "TestFeature",
            FeatureValueIdentifier.FeatureSet(featureSetId),
            FeatureValue.Create("featureset-value"));
        
        await Store.SetAsync(
            "TestFeature",
            FeatureValueIdentifier.Tenant(tenant2.Id),
            FeatureValue.Create("tenant-2-value"));

        // Ambient tenant must not affect the explicitly requested tenant
        TenantContextAccessor.Set(tenant2);

        var result = await Contributor.FindAsync(
            definition,
            FeatureValueIdentifier.Tenant(tenant.Id));

        result.ShouldNotBeNull();
        result.Get<string>().ShouldBe("featureset-value");
    }

    [Fact]
    public async Task ShouldReturnNullWhenTenantIdentifierHasNoAssignment()
    {
        var definition = new FeatureDefinition("TestFeature");
        var tenant = new TenantContext(Guid.NewGuid(), "tenant1", "Tenant 1");

        await Store.SetAsync(
            "TestFeature",
            FeatureValueIdentifier.FeatureSet(Guid.NewGuid()),
            FeatureValue.Create("featureset-value"));

        var result = await Contributor.FindAsync(
            definition,
            FeatureValueIdentifier.Tenant(tenant.Id));

        result.ShouldBeNull();
    }

    [Fact]
    public async Task ShouldReturnNullWhenTenantIdentifierAssignmentIsNotActive()
    {
        var definition = new FeatureDefinition("TestFeature");
        var tenant = new TenantContext(Guid.NewGuid(), "tenant1", "Tenant 1");
        var featureSetId = Guid.NewGuid();

        await AssignAsync(tenant.Id, featureSetId, Current.AddDays(-2), Current.AddDays(-1));

        await Store.SetAsync(
            "TestFeature",
            FeatureValueIdentifier.FeatureSet(featureSetId),
            FeatureValue.Create("featureset-value"));

        var result = await Contributor.FindAsync(
            definition,
            FeatureValueIdentifier.Tenant(tenant.Id));

        result.ShouldBeNull();
    }

    [Fact]
    public async Task ShouldReturnNullWhenTenantIdentifierKeyIsNotGuid()
    {
        var definition = new FeatureDefinition("TestFeature");

        var result = await Contributor.FindAsync(
            definition,
            new FeatureValueIdentifier(IFeatureValueContributor.Tenant, "not-a-guid"));

        result.ShouldBeNull();
    }

    [Fact]
    public async Task ShouldReturnNullWhenIdentifierIsNeitherFeatureSetNorTenant()
    {
        var definition = new FeatureDefinition("TestFeature");

        await Store.SetAsync(
            "TestFeature",
            FeatureValueIdentifier.FeatureSet(Guid.NewGuid()),
            FeatureValue.Create("featureset-value"));

        var result = await Contributor.FindAsync(
            definition,
            new FeatureValueIdentifier("D", null));

        result.ShouldBeNull();
    }

    // FindAsync (multiple, identifier)

    [Fact]
    public async Task ShouldReturnValuesForMultipleFeaturesWithFeatureSetIdentifier()
    {
        var definitions = new[]
        {
            new FeatureDefinition("Feature1"),
            new FeatureDefinition("Feature2"),
            new FeatureDefinition("Feature3")
        };
        var featureSetId = Guid.NewGuid();
        var identifier = FeatureValueIdentifier.FeatureSet(featureSetId);

        await Store.SetAsync("Feature1", identifier, FeatureValue.Create("value1"));
        await Store.SetAsync("Feature3", identifier, FeatureValue.Create("value3"));

        var result = await Contributor.FindAsync(definitions, identifier);

        result.Count.ShouldBe(2);
        result["Feature1"].Get<string>().ShouldBe("value1");
        result["Feature3"].Get<string>().ShouldBe("value3");
        result.ShouldNotContainKey("Feature2");
    }

    [Fact]
    public async Task ShouldReturnValuesForMultipleFeaturesWithTenantIdentifier()
    {
        var definitions = new[]
        {
            new FeatureDefinition("Feature1"),
            new FeatureDefinition("Feature2"),
            new FeatureDefinition("Feature3")
        };
        var tenant = new TenantContext(Guid.NewGuid(), "tenant1", "Tenant 1");
        var featureSetId = Guid.NewGuid();

        await AssignAsync(tenant.Id, featureSetId);

        var identifier = FeatureValueIdentifier.FeatureSet(featureSetId);
        await Store.SetAsync("Feature1", identifier, FeatureValue.Create("value1"));
        await Store.SetAsync("Feature3", identifier, FeatureValue.Create("value3"));

        var result = await Contributor.FindAsync(
            definitions,
            FeatureValueIdentifier.Tenant(tenant.Id));

        result.Count.ShouldBe(2);
        result["Feature1"].Get<string>().ShouldBe("value1");
        result["Feature3"].Get<string>().ShouldBe("value3");
        result.ShouldNotContainKey("Feature2");
    }

    [Fact]
    public async Task ShouldReturnEmptyForMultipleFeaturesWhenTenantIdentifierHasNoAssignment()
    {
        var definitions = new[]
        {
            new FeatureDefinition("Feature1"),
            new FeatureDefinition("Feature2")
        };
        var tenant = new TenantContext(Guid.NewGuid(), "tenant1", "Tenant 1");

        await Store.SetAsync(
            "Feature1",
            FeatureValueIdentifier.FeatureSet(Guid.NewGuid()),
            FeatureValue.Create("value1"));

        var result = await Contributor.FindAsync(
            definitions,
            FeatureValueIdentifier.Tenant(tenant.Id));

        result.ShouldBeEmpty();
    }

    [Fact]
    public async Task ShouldReturnEmptyForMultipleFeaturesWhenIdentifierIsNeitherFeatureSetNorTenant()
    {
        var definitions = new[]
        {
            new FeatureDefinition("Feature1"),
            new FeatureDefinition("Feature2")
        };

        await Store.SetAsync(
            "Feature1",
            FeatureValueIdentifier.FeatureSet(Guid.NewGuid()),
            FeatureValue.Create("value1"));

        var result = await Contributor.FindAsync(
            definitions,
            new FeatureValueIdentifier("D", null));

        result.ShouldBeEmpty();
    }

    protected virtual Task AssignAsync(
        Guid tenantId,
        Guid featureSetId,
        DateTime? start = null,
        DateTime? end = null)
    {
        return FeatureSetStore.AssignAsync(
            tenantId,
            new FeatureSetAssignment(
                featureSetId,
                start ?? Current.AddDays(-1),
                end ?? Current.AddDays(1)));
    }
}

file class TestTimeProvider(DateTimeOffset now) : TimeProvider
{
    public DateTimeOffset Now { get; set; } = now;

    public override DateTimeOffset GetUtcNow() => Now;
}