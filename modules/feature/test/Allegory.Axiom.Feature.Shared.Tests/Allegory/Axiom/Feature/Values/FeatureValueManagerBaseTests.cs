using System;
using System.Threading.Tasks;
using Allegory.Axiom.DependencyInjection;
using Allegory.Axiom.Exceptions;
using Allegory.Axiom.MultiTenancy;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Feature;

public class FeatureValueManagerBaseTests : IntegrationTest
{
    private static readonly TenantContext Tenant = new(
        Guid.Parse("11111111-2222-3333-4444-555555555555"), "acme", "ACME");

    protected IFeatureValueManager Manager => Service<IFeatureValueManager>();
    protected IFeatureValueStore Store => Service<IFeatureValueStore>();
    protected IFeatureSetStore FeatureSetStore => Service<IFeatureSetStore>();
    protected IFeatureDefinitionStore DefinitionStore => Service<IFeatureDefinitionStore>();
    protected ITenantContextAccessor TenantContextAccessor => Service<ITenantContextAccessor>();

    // FindAsync (Single)

    [Fact]
    public async Task ShouldReturnValueFromHighestPriorityContributor()
    {
        var tenant = new TenantContext(Guid.NewGuid(), "tenant1", "Tenant 1");
        var featureSetId = Guid.NewGuid();

        await FeatureSetStore.AssignAsync(
            tenant.Id,
            new FeatureSetAssignment(featureSetId, DateTime.UtcNow.AddDays(-1), DateTime.UtcNow.AddDays(1)));

        await Store.SetAsync(
            TestContributor.Default,
            FeatureValueIdentifier.FeatureSet(featureSetId),
            FeatureValue.Create("featureset-value"));

        await Store.SetAsync(
            TestContributor.Default,
            FeatureValueIdentifier.Tenant(tenant.Id),
            FeatureValue.Create("tenant-value"));

        TenantContextAccessor.Set(tenant);

        var result = await Manager.FindAsync<string>(TestContributor.Default);

        result.ShouldBe("tenant-value"); // Tenant wins over FeatureSet and Default
    }

    [Fact]
    public async Task ShouldFallBackToNextContributorWhenHigherReturnsNull()
    {
        var tenant = new TenantContext(Guid.NewGuid(), "tenant1", "Tenant 1");
        var featureSetId = Guid.NewGuid();

        await FeatureSetStore.AssignAsync(
            tenant.Id,
            new FeatureSetAssignment(featureSetId, DateTime.UtcNow.AddDays(-1), DateTime.UtcNow.AddDays(1)));

        await Store.SetAsync(
            TestContributor.Default,
            FeatureValueIdentifier.FeatureSet(featureSetId),
            FeatureValue.Create("featureset-value"));

        TenantContextAccessor.Set(tenant);

        var result = await Manager.FindAsync<string>(TestContributor.Default);

        result.ShouldBe("featureset-value"); // No tenant value, FeatureSet wins over Default
    }

    [Fact]
    public async Task ShouldIgnoreFeatureSetValueWhenAssignmentIsNotActive()
    {
        var featureSetId1 = Guid.NewGuid();
        var featureSetId2 = Guid.NewGuid();
        var expiredTenant = new TenantContext(Guid.NewGuid(), "expired", "Expired");
        var futureTenant = new TenantContext(Guid.NewGuid(), "future", "Future");

        await FeatureSetStore.AssignAsync(
            expiredTenant.Id,
            new FeatureSetAssignment(featureSetId1, DateTime.UtcNow.AddDays(-2), DateTime.UtcNow.AddDays(-1)));

        await FeatureSetStore.AssignAsync(
            futureTenant.Id,
            new FeatureSetAssignment(featureSetId2, DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(2)));

        await Store.SetAsync(
            TestContributor.Default,
            FeatureValueIdentifier.FeatureSet(featureSetId1),
            FeatureValue.Create("expired-value"));

        await Store.SetAsync(
            TestContributor.Default,
            FeatureValueIdentifier.FeatureSet(featureSetId2),
            FeatureValue.Create("future-value"));

        TenantContextAccessor.Set(expiredTenant);
        (await Manager.FindAsync<string>(TestContributor.Default)).ShouldBe("default-value");

        TenantContextAccessor.Set(futureTenant);
        (await Manager.FindAsync<string>(TestContributor.Default)).ShouldBe("default-value");
    }

    [Fact]
    public async Task ShouldReturnDefaultValueWhenContributorHasNoValue()
    {
        var result = await Manager.FindAsync<string>(TestContributor.Default);

        result.ShouldBe("default-value");
    }

    [Fact]
    public async Task ShouldSupportComplexObjects()
    {
        var config = new SmtpFeature(["a", "b"], true, new SmtpChildFeature(1));

        await Manager.SetAsync(
            TestContributor.Smtp,
            FeatureValueIdentifier.Tenant(null),
            config);

        var result = await Manager.FindAsync<SmtpFeature>(TestContributor.Smtp);
        result.ShouldNotBeNull();
        result.AllowedDomains.ShouldBe(["a", "b"]);
        result.AdditionalSet.ShouldBeTrue();
        result.Child.MaxCount.ShouldBe(1);
    }

    [Fact]
    public async Task ShouldThrowWhenFeatureNotDefined()
    {
        var result = await Should.ThrowAsync<NotFoundException>(async () =>
        {
            await Manager.FindAsync("NonExistentFeature");
        });

        result.Code.ShouldBe(FeatureExceptionCodes.DefinitionNotFound);
    }

    [Fact]
    public async Task ShouldThrowWhenValueDoesNotExist()
    {
        var result = await Should.ThrowAsync<NotFoundException>(async () =>
        {
            await Manager.GetAsync(TestContributor.Feature1);
        });

        result.Code.ShouldBe(FeatureExceptionCodes.ValueNotFound);
    }

    // FindAsync (IEnumerable)

    [Fact]
    public async Task ShouldReturnValuesForMultipleSettings()
    {
        await Store.SetAsync(
            TestContributor.Feature1,
            FeatureValueIdentifier.Tenant(null),
            FeatureValue.Create("value-a"));

        await Store.SetAsync(
            TestContributor.Feature2,
            FeatureValueIdentifier.Tenant(null),
            FeatureValue.Create("value-b"));

        var result = await Manager.FindAsync(
        [
            TestContributor.Feature1, TestContributor.Feature2, TestContributor.Feature3, "NonExistent"
        ]);

        result.Count.ShouldBe(3);
        result[TestContributor.Feature1].ShouldNotBeNull();
        result[TestContributor.Feature1]!.Get<string>().ShouldBe("value-a");
        result[TestContributor.Feature2]!.Get<string>().ShouldBe("value-b");
        result[TestContributor.Feature3].ShouldBeNull();
        result.ShouldNotContainKey("NonExistent");
    }

    [Fact]
    public async Task ShouldRespectContributorPriorityAcrossAllSettings()
    {
        await Store.SetAsync(
            TestContributor.Feature1,
            FeatureValueIdentifier.Tenant(Tenant.Id),
            FeatureValue.Create("tenant-a"));

        TenantContextAccessor.Set(Tenant);

        var result = await Manager.FindAsync(new[] {TestContributor.Feature1, TestContributor.Default});
        result[TestContributor.Feature1]!.Get<string>().ShouldBe("tenant-a"); // Tenant wins
        result[TestContributor.Default]!.Get<string>().ShouldBe("default-value"); // Default wins (no tenant value)
    }

    [Fact]
    public async Task ShouldReturnValuesFromDifferentContributorsForMultipleFeatures()
    {
        var tenant = new TenantContext(Guid.NewGuid(), "tenant1", "Tenant 1");
        var featureSetId = Guid.NewGuid();

        await FeatureSetStore.AssignAsync(
            tenant.Id,
            new FeatureSetAssignment(featureSetId, DateTime.UtcNow.AddDays(-1), DateTime.UtcNow.AddDays(1)));

        await Store.SetAsync(
            TestContributor.Feature1,
            FeatureValueIdentifier.Tenant(tenant.Id),
            FeatureValue.Create("tenant-value"));

        await Store.SetAsync(
            TestContributor.Feature2,
            FeatureValueIdentifier.FeatureSet(featureSetId),
            FeatureValue.Create("featureset-value"));

        TenantContextAccessor.Set(tenant);

        var result = await Manager.FindAsync(
        [
            TestContributor.Feature1, TestContributor.Feature2, TestContributor.Default
        ]);

        result.Count.ShouldBe(3);
        result[TestContributor.Feature1]!.Get<string>().ShouldBe("tenant-value"); // Tenant wins
        result[TestContributor.Feature2]!.Get<string>().ShouldBe("featureset-value"); // No tenant value, FeatureSet wins
        result[TestContributor.Default]!.Get<string>().ShouldBe("default-value"); // Neither, Default wins
    }

    // FindAsync (Single) (identifier)

    [Fact]
    public async Task ShouldStartFromSpecifiedIdentifierAndIgnoreHigherPriorityContributors()
    {
        var tenant1 = new TenantContext(Guid.NewGuid(), "tenant1", "Tenant 1");
        var tenant2 = new TenantContext(Guid.NewGuid(), "tenant2", "Tenant 2");

        await Store.SetAsync(
            TestContributor.Feature1,
            FeatureValueIdentifier.Tenant(tenant1.Id),
            FeatureValue.Create("tenant-1-value"));

        await Store.SetAsync(
            TestContributor.Feature1,
            FeatureValueIdentifier.Tenant(tenant2.Id),
            FeatureValue.Create("tenant-2-value"));

        TenantContextAccessor.Set(tenant2);

        var result = await Manager.FindAsync(
            TestContributor.Feature1,
            FeatureValueIdentifier.Tenant(tenant1.Id));

        result.ShouldNotBeNull();
        result.Get<string>().ShouldBe("tenant-1-value");
    }

    [Fact]
    public async Task ShouldFallBackToNextContributorWhenIdentifierHasNoValue()
    {
        var tenant = new TenantContext(Guid.NewGuid(), "tenant1", "Tenant 1");
        var featureSetId = Guid.NewGuid();

        await FeatureSetStore.AssignAsync(
            tenant.Id,
            new FeatureSetAssignment(featureSetId, DateTime.UtcNow.AddDays(-1), DateTime.UtcNow.AddDays(1)));

        await Store.SetAsync(
            TestContributor.Feature1,
            FeatureValueIdentifier.FeatureSet(featureSetId),
            FeatureValue.Create("featureset-value"));

        // Ambient tenant must not affect the explicitly requested tenant
        TenantContextAccessor.Set(new TenantContext(Guid.NewGuid(), "other", "Other"));

        var result = await Manager.FindAsync(
            TestContributor.Feature1,
            FeatureValueIdentifier.Tenant(tenant.Id));

        result.ShouldNotBeNull();
        result.Get<string>().ShouldBe("featureset-value"); // No tenant value, FeatureSet of the tenant wins
    }

    [Fact]
    public async Task ShouldReturnFeatureSetValueWhenStartingFromFeatureSetIdentifier()
    {
        var featureSetId = Guid.NewGuid();

        await Store.SetAsync(
            TestContributor.Feature1,
            FeatureValueIdentifier.Tenant(Guid.NewGuid()),
            FeatureValue.Create("tenant-value"));

        await Store.SetAsync(
            TestContributor.Feature1,
            FeatureValueIdentifier.FeatureSet(featureSetId),
            FeatureValue.Create("featureset-value"));

        var result = await Manager.FindAsync(
            TestContributor.Feature1,
            FeatureValueIdentifier.FeatureSet(featureSetId));

        result.ShouldNotBeNull();
        result.Get<string>().ShouldBe("featureset-value"); // Higher priority Tenant contributor is skipped
    }

    [Fact]
    public async Task ShouldFallBackToDefaultValueWhenIdentifierChainHasNoValue()
    {
        var definition = await DefinitionStore.GetAsync(TestContributor.Default);

        var result = await Manager.FindAsync(definition, FeatureValueIdentifier.Tenant(Tenant.Id));

        result.ShouldNotBeNull();
        result.Get<string>().ShouldBe("default-value");

        var withoutDefault = await Manager.FindAsync(
            TestContributor.Feature1,
            FeatureValueIdentifier.Tenant(Tenant.Id));

        withoutDefault.ShouldBeNull();
    }

    // FindAsync (IEnumerable) (identifier)

    [Fact]
    public async Task ShouldReturnValuesWithIdentifier()
    {
        await Store.SetAsync(
            TestContributor.Feature1,
            FeatureValueIdentifier.Tenant(Tenant.Id),
            FeatureValue.Create("tenant-value"));

        var definitions = new[]
        {
            await DefinitionStore.GetAsync(TestContributor.Feature1),
            await DefinitionStore.GetAsync(TestContributor.Feature2),
            await DefinitionStore.GetAsync(TestContributor.Default)
        };

        var result = await Manager.FindAsync(definitions, FeatureValueIdentifier.Tenant(Tenant.Id));

        result.Count.ShouldBe(3);
        result[TestContributor.Feature1]!.Get<string>().ShouldBe("tenant-value");
        result[TestContributor.Feature2].ShouldBeNull();
        result[TestContributor.Default]!.Get<string>().ShouldBe("default-value");
    }
}

[Dependency<IFeatureDefinitionContributor>]
file class TestContributor : IFeatureDefinitionContributor, ISingletonService
{
    public const string Feature1 = "Feature1";
    public const string Feature2 = "Feature2";
    public const string Feature3 = "Feature3";

    public const string Default = "DefaultFeature";
    public const string Smtp = "SMTP";

    public void Contribute(FeatureDefinitionContext context)
    {
        context.Add(
            new FeatureDefinition(Feature1),
            new FeatureDefinition(Feature2),
            new FeatureDefinition(Feature3),
            FeatureDefinition.Create(Default, "default-value"),
            new FeatureDefinition(Smtp));
    }
}

file record SmtpFeature(string[] AllowedDomains, bool AdditionalSet, SmtpChildFeature Child);

file record SmtpChildFeature(int MaxCount);