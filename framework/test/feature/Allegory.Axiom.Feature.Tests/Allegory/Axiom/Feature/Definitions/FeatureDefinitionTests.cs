using System;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Feature;

public class FeatureDefinitionTests
{
    [Fact]
    public void ShouldCreate()
    {
        var definition = new FeatureDefinition(
            "TestFeature",
            defaultValue: FeatureValue.Create("default"),
            isPublic: true);

        definition.Name.ShouldBe("TestFeature");
        definition.IsPublic.ShouldBeTrue();

        definition.DefaultValue.ShouldNotBeNull();
        definition.DefaultValue.Value.GetString().ShouldBe("default");
    }

    [Fact]
    public void ShouldCreateWithGenericDefaultValue()
    {
        var definition = FeatureDefinition.Create(
            "TypedFeature",
            new TestFeature {AllowedExtensions = ["pdf", "xml"], MaxUserCount = 587});

        definition.Name.ShouldBe("TypedFeature");
        definition.IsPublic.ShouldBeFalse();

        definition.DefaultValue.ShouldNotBeNull();
        var config = definition.DefaultValue.Get<TestFeature>();
        config.AllowedExtensions.ShouldBe(["pdf", "xml"]);
        config.MaxUserCount.ShouldBe(587);
    }

    [Fact]
    public void ShouldClonePreserveOriginalValues()
    {
        var original = FeatureDefinition.Create(
            "Original",
            new TestFeature {AllowedExtensions = ["xml", "pdf"], MaxUserCount = 1});
        var cloned = original.Clone(isPublic: true);

        cloned.Name.ShouldBe("Original");
        cloned.DefaultValue.ShouldBe(original.DefaultValue);
        cloned.IsPublic.ShouldBeTrue();
    }

    [Fact]
    public void ShouldGenericClonePreserveOriginalValues()
    {
        var original = FeatureDefinition.Create(
            "Original",
            new TestFeature {AllowedExtensions = ["pdf"], MaxUserCount = 1},
            isPublic: true);

        var cloned = original.Clone(new TestFeature {AllowedExtensions = ["xml"], MaxUserCount = 2});

        cloned.Name.ShouldBe("Original");
        cloned.IsPublic.ShouldBeTrue();

        cloned.DefaultValue.ShouldNotBe(original.DefaultValue);
        cloned.DefaultValue.ShouldNotBeNull();
        var config = cloned.DefaultValue.Get<TestFeature>();
        config.AllowedExtensions.ShouldBe(["xml"]);
        config.MaxUserCount.ShouldBe(2);
    }
}

file class TestFeature
{
    public string[] AllowedExtensions { get; set; } = Array.Empty<string>();
    public int MaxUserCount { get; set; }
}