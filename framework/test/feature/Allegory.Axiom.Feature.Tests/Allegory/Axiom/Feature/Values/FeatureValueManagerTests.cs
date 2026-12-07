using System;
using System.Threading.Tasks;
using Allegory.Axiom.DependencyInjection;
using Allegory.Axiom.MultiTenancy;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Feature;

public class FeatureValueManagerTests(
    IntegrationTestFixture fixture) :
    IClassFixture<IntegrationTestFixture>,
    IDisposable
{
    private static readonly TenantContext Tenant = new(
        Guid.Parse("11111111-2222-3333-4444-555555555555"), "acme", "ACME");

    protected IFeatureValueManager Manager => fixture.Service<IFeatureValueManager>();
    protected IFeatureValueStore Store => fixture.Service<IFeatureValueStore>();
    protected ITenantContextAccessor TenantContextAccessor => fixture.Service<ITenantContextAccessor>();

    public void Dispose() => ((MockFeatureValueStore) Store).Store.Clear();

    [Fact]
    public async Task ShouldReturnDefaultValueWhenContributorHasNoValue()
    {
        var result = await Manager.FindAsync<string>(TestContributor.Default);

        result.ShouldBe("default-value");
    }
}

[Dependency<IFeatureDefinitionContributor>]
file class TestContributor : IFeatureDefinitionContributor, ISingletonService
{
    public const string Feature1 = "Feature1";
    public const string Feature2 = "Feature2";
    public const string Feature3 = "Feature3";

    public const string Default = "DefaultSetting";

    public void Contribute(FeatureDefinitionContext context)
    {
        context.Add(
            new FeatureDefinition(Feature1),
            new FeatureDefinition(Feature2),
            new FeatureDefinition(Feature3),
            FeatureDefinition.Create(Default, "default-value"));
    }
}

file record SmtpFeature(string[] AllowedDomains, bool AdditionalSet, SmtpChildFeature Child);

file record SmtpChildFeature(int MaxCount);