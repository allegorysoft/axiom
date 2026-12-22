using System;
using System.Threading.Tasks;
using Allegory.Axiom.DependencyInjection;
using Allegory.Axiom.Exceptions;
using Allegory.Axiom.MultiTenancy;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Feature;

public class FeatureValueManagerTests(
    IntegrationTestFixture fixture) :
    SharedIntegrationTest(fixture),
    IDisposable
{
    private static readonly TenantContext Tenant = new(
        Guid.Parse("11111111-2222-3333-4444-555555555555"), "acme", "ACME");

    protected IFeatureValueManager Manager => Fixture.Service<IFeatureValueManager>();
    protected IFeatureValueStore Store => Fixture.Service<IFeatureValueStore>();
    protected IFeatureDefinitionStore DefinitionStore => Fixture.Service<IFeatureDefinitionStore>();
    protected ITenantContextAccessor TenantContextAccessor => Fixture.Service<ITenantContextAccessor>();

    public void Dispose() => ((MockFeatureValueStore) Store).Store.Clear();

    // FindAsync (Single)

    // Add: ShouldReturnValueFromHighestPriorityContributor
    // Add: ShouldFallBackToNextContributorWhenHigherReturnsNull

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

    // Add: ShouldFallBackToNextContributorWhenIdentifierHasNoValue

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

    // SetAsync

    [Fact]
    public async Task ShouldStoreValueForContributor()
    {
        await Manager.SetAsync(
            TestContributor.Feature1,
            FeatureValueIdentifier.Tenant(Tenant.Id),
            "tenant-value");

        var stored = await Store.FindAsync(
            TestContributor.Feature1,
            FeatureValueIdentifier.Tenant(Tenant.Id));

        stored.ShouldNotBeNull();
        stored.Get<string>().ShouldBe("tenant-value");
    }

    [Fact]
    public async Task ShouldRemoveValueWhenEqualToFallback()
    {
        // Definition default is the only fallback for a tenant identifier

        var definition = await DefinitionStore.GetAsync(TestContributor.Default);

        await Manager.SetAsync(
            definition,
            FeatureValueIdentifier.Tenant(Tenant.Id),
            "default-value");

        var tenantValue = await Store.FindAsync(
            TestContributor.Default,
            FeatureValueIdentifier.Tenant(Tenant.Id));
        tenantValue.ShouldBeNull();
    }

    [Fact]
    public async Task ShouldStoreValueWhenItDiffersFromFallbackValue()
    {
        await Manager.SetAsync(
            TestContributor.Default,
            FeatureValueIdentifier.Tenant(Tenant.Id),
            "tenant-value");

        var tenantValue = await Store.FindAsync(
            TestContributor.Default,
            FeatureValueIdentifier.Tenant(Tenant.Id));

        tenantValue.ShouldNotBeNull();
        tenantValue.Get<string>().ShouldBe("tenant-value");
    }

    [Fact]
    public async Task ShouldSkipFallbackCheckWhenDisabled()
    {
        await Manager.SetAsync(
            TestContributor.Default,
            FeatureValueIdentifier.Tenant(Tenant.Id),
            "default-value",
            checkFallbackValue: false);

        var tenantValue = await Store.FindAsync(
            TestContributor.Default,
            FeatureValueIdentifier.Tenant(Tenant.Id));

        tenantValue.ShouldNotBeNull();
        tenantValue.Get<string>().ShouldBe("default-value");
    }

    [Fact]
    public async Task ShouldThrowWhenContributorIsDefault()
    {
        var exception = await Should.ThrowAsync<BusinessException>(async () =>
        {
            await Manager.SetAsync(
                TestContributor.Feature1,
                new FeatureValueIdentifier(DefaultFeatureValueContributor.ContributorName, null),
                "default-value");
        });

        exception.Code.ShouldBe(FeatureExceptionCodes.ContributorDoesNotSupportUpdates);
    }
}

[Dependency<IFeatureDefinitionContributor>]
file class TestContributor : IFeatureDefinitionContributor, ISingletonService
{
    public const string Feature1 = "Feature1";
    public const string Feature2 = "Feature2";
    public const string Feature3 = "Feature3";

    public const string Default = "DefaultSetting";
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