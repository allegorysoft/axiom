using System;
using System.Threading.Tasks;
using Allegory.Axiom.DependencyInjection;
using Allegory.Axiom.Exceptions;
using Allegory.Axiom.MultiTenancy;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Feature;

public class FeatureValueManagerTests : IntegrationTest
{
    private static readonly TenantContext Tenant = new(
        Guid.Parse("11111111-2222-3333-4444-555555555555"), "acme", "ACME");

    protected IFeatureValueManager Manager => Service<IFeatureValueManager>();
    protected IFeatureValueStore Store => Service<IFeatureValueStore>();
    protected IFeatureDefinitionStore DefinitionStore => Service<IFeatureDefinitionStore>();

    // SetAsync

    [Fact]
    public async Task ShouldStoreValueForContributor()
    {
        await RunInUnitOfWorkAsync(_ => Manager.SetAsync(
            TestContributor.Feature1,
            FeatureValueIdentifier.Tenant(Tenant.Id),
            "tenant-value"));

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

        await RunInUnitOfWorkAsync(_ => Manager.SetAsync(
            definition,
            FeatureValueIdentifier.Tenant(Tenant.Id),
            "default-value"));

        var tenantValue = await Store.FindAsync(
            TestContributor.Default,
            FeatureValueIdentifier.Tenant(Tenant.Id));
        tenantValue.ShouldBeNull();
    }

    [Fact]
    public async Task ShouldStoreValueWhenItDiffersFromFallbackValue()
    {
        await RunInUnitOfWorkAsync(_ => Manager.SetAsync(
            TestContributor.Default,
            FeatureValueIdentifier.Tenant(Tenant.Id),
            "tenant-value"));

        var tenantValue = await Store.FindAsync(
            TestContributor.Default,
            FeatureValueIdentifier.Tenant(Tenant.Id));

        tenantValue.ShouldNotBeNull();
        tenantValue.Get<string>().ShouldBe("tenant-value");
    }

    [Fact]
    public async Task ShouldSkipFallbackCheckWhenDisabled()
    {
        await RunInUnitOfWorkAsync(_ => Manager.SetAsync(
            TestContributor.Default,
            FeatureValueIdentifier.Tenant(Tenant.Id),
            "default-value",
            checkFallbackValue: false));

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
            await RunInUnitOfWorkAsync(_ => Manager.SetAsync(
                TestContributor.Feature1,
                new FeatureValueIdentifier(DefaultFeatureValueContributor.ContributorName, null),
                "default-value"));
        });

        exception.Code.ShouldBe(FeatureExceptionCodes.ContributorDoesNotSupportUpdates);
    }
}

[Dependency<IFeatureDefinitionContributor>]
file class TestContributor : IFeatureDefinitionContributor, ISingletonService
{
    public const string Feature1 = "ValueManager.Feature1";
    public const string Feature2 = "ValueManager.Feature2";
    public const string Feature3 = "ValueManager.Feature3";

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