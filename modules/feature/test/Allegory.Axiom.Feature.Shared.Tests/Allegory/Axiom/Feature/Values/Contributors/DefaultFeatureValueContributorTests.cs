using System;
using System.Threading.Tasks;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Feature;

public class DefaultFeatureValueContributorTests
{
    internal DefaultFeatureValueContributor Contributor { get; } = new();

    [Fact]
    public void ShouldExposeCorrectProperties()
    {
        Contributor.Name.ShouldBe(DefaultFeatureValueContributor.ContributorName);
    }

    [Fact]
    public async Task ShouldReturnDefaultValueFromDefinition()
    {
        var definition = new FeatureDefinition(
            "TestFeature",
            FeatureValue.Create("default-value"));

        var result = await Contributor.FindAsync(definition);

        result.ShouldNotBeNull();
        result.Get<string>().ShouldBe("default-value");
    }

    [Fact]
    public async Task ShouldReturnNullWhenNoDefaultValue()
    {
        var definition = new FeatureDefinition("TestFeature");

        var result = await Contributor.FindAsync(definition);

        result.ShouldBeNull();
    }

    [Fact]
    public async Task ShouldReturnDefaultsForMultipleFeatures()
    {
        var definitions = new[]
        {
            new FeatureDefinition(
                "Feature1",
                defaultValue: FeatureValue.Create("value1")),
            new FeatureDefinition(
                "Feature2",
                defaultValue: FeatureValue.Create("value2")),
            new FeatureDefinition("Feature3") // No default
        };

        var result = await Contributor.FindAsync(definitions);

        result.Count.ShouldBe(2); // Only features with defaults
        result["Feature1"].Get<string>().ShouldBe("value1");
        result["Feature2"].Get<string>().ShouldBe("value2");
        result.ShouldNotContainKey("Feature3");
    }

    [Fact]
    public async Task ShouldReturnValueWithIdentifier()
    {
        var definition = new FeatureDefinition(
            "TestFeature",
            FeatureValue.Create("default-value"));

        var result = await Contributor.FindAsync(
            definition,
            FeatureValueIdentifier.FeatureSet(Guid.NewGuid()));

        result.ShouldNotBeNull();
        result.Get<string>().ShouldBe("default-value");
    }

    [Fact]
    public async Task ShouldReturnDefaultsForMultipleFeaturesWithIdentifier()
    {
        var definitions = new[]
        {
            new FeatureDefinition(
                "Feature1",
                defaultValue: FeatureValue.Create("value1")),
            new FeatureDefinition(
                "Feature2",
                defaultValue: FeatureValue.Create("value2")),
            new FeatureDefinition("Feature3") // No default
        };

        var result = await Contributor.FindAsync(definitions, FeatureValueIdentifier.Tenant(null));

        result.Count.ShouldBe(2);
        result["Feature1"].Get<string>().ShouldBe("value1");
        result["Feature2"].Get<string>().ShouldBe("value2");
        result.ShouldNotContainKey("Feature3");
    }
}
