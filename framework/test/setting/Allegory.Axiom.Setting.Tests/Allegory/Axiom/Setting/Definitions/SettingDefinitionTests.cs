using System.Text.Json;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Setting.Definitions;

public class SettingDefinitionTests
{
    [Fact]
    public void ShouldCreateDefinition()
    {
        var definition = new SettingDefinition(
            "TestSetting",
            defaultValue: new SettingValue(JsonSerializer.SerializeToElement("default")),
            isPublic: true,
            isEncrypted: true,
            contributors: ["Contributor1", "Contributor2"]);

        definition.Name.ShouldBe("TestSetting");
        definition.IsPublic.ShouldBeTrue();
        definition.IsEncrypted.ShouldBeTrue();
        definition.Contributors.ShouldBe(["Contributor1", "Contributor2"]);

        definition.DefaultValue.ShouldNotBeNull();
        definition.DefaultValue.Value.GetString().ShouldBe("default");
    }

    [Fact]
    public void ShouldCreateDefinitionWithGenericDefaultValue()
    {
        var definition = SettingDefinition.Create(
            "TypedSetting",
            new TestConfig {Host = "localhost", Port = 587});

        definition.Name.ShouldBe("TypedSetting");
        definition.IsPublic.ShouldBeFalse();
        definition.IsEncrypted.ShouldBeFalse();
        definition.Contributors.ShouldBeEmpty();

        definition.DefaultValue.ShouldNotBeNull();
        var config = definition.DefaultValue.Get<TestConfig>();
        config.Host.ShouldBe("localhost");
        config.Port.ShouldBe(587);
    }

    [Fact]
    public void CloneShouldPreserveOriginalValues()
    {
        var original = SettingDefinition.Create("Original", new TestConfig {Host = "a", Port = 1});
        var cloned = original.Clone(isPublic: true);

        cloned.Name.ShouldBe("Original");
        cloned.DefaultValue.ShouldBe(original.DefaultValue);
        cloned.IsPublic.ShouldBeTrue();
        cloned.IsEncrypted.ShouldBeFalse();
        cloned.Contributors.ShouldBe(original.Contributors);
    }

    [Fact]
    public void GenericCloneShouldPreserveOriginalValues()
    {
        var original = SettingDefinition.Create(
            "Original",
            new TestConfig {Host = "a", Port = 1},
            isPublic: true);

        var cloned = original.Clone(new TestConfig {Host = "b", Port = 2});

        cloned.Name.ShouldBe("Original");
        cloned.IsPublic.ShouldBeTrue();
        cloned.IsEncrypted.ShouldBeFalse();
        cloned.Contributors.ShouldBe(original.Contributors);

        cloned.DefaultValue.ShouldNotBe(original.DefaultValue);
        cloned.DefaultValue.ShouldNotBeNull();
        var config = cloned.DefaultValue.Get<TestConfig>();
        config.Host.ShouldBe("b");
        config.Port.ShouldBe(2);
    }
}

file class TestConfig
{
    public string Host { get; set; } = "";
    public int Port { get; set; }
}