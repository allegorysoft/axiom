using System.Threading.Tasks;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Setting;

public class DefaultSettingValueContributorTests
{
    internal DefaultSettingValueContributor Contributor { get; } = new();

    [Fact]
    public void ShouldExposeCorrectProperties()
    {
        Contributor.Name.ShouldBe(DefaultSettingValueContributor.ContributorName);
        Contributor.IsEncrypted.ShouldBeFalse();
    }

    [Fact]
    public async Task ShouldReturnDefaultValueFromDefinition()
    {
        var definition = new SettingDefinition(
            "TestSetting",
            SettingValue.Create("default-value"));

        var result = await Contributor.FindAsync(definition);

        result.ShouldNotBeNull();
        result.Get<string>().ShouldBe("default-value");
    }

    [Fact]
    public async Task ShouldReturnNullWhenNoDefaultValue()
    {
        var definition = new SettingDefinition("TestSetting");

        var result = await Contributor.FindAsync(definition);

        result.ShouldBeNull();
    }

    [Fact]
    public async Task ShouldReturnDefaultsForMultipleDefinitions()
    {
        var definitions = new[]
        {
            new SettingDefinition(
                "Setting1",
                defaultValue: SettingValue.Create("value1")),
            new SettingDefinition(
                "Setting2",
                defaultValue: SettingValue.Create("value2")),
            new SettingDefinition("Setting3") // No default
        };

        var result = await Contributor.FindAsync(definitions);

        result.Count.ShouldBe(2); // Only settings with defaults
        result["Setting1"].ShouldNotBeNull();
        result["Setting1"]!.Get<string>().ShouldBe("value1");
        result["Setting2"]!.Get<string>().ShouldBe("value2");
        result.ShouldNotContainKey("Setting3");
    }

    [Fact]
    public async Task ShouldReturnValueWithIdentifier()
    {
        var definition = new SettingDefinition(
            "TestSetting",
            SettingValue.Create("default-value"));

        var result = await Contributor.FindAsync(definition, SettingValueIdentifier.User("user-123"));

        result.ShouldNotBeNull();
        result.Get<string>().ShouldBe("default-value");
    }

    [Fact]
    public async Task ShouldReturnDefaultsForMultipleDefinitionsWithIdentifier()
    {
        var definitions = new[]
        {
            new SettingDefinition(
                "Setting1",
                defaultValue: SettingValue.Create("value1")),
            new SettingDefinition(
                "Setting2",
                defaultValue: SettingValue.Create("value2")),
            new SettingDefinition("Setting3") // No default
        };

        var result = await Contributor.FindAsync(definitions, SettingValueIdentifier.Global);

        result.Count.ShouldBe(2);
        result["Setting1"]!.Get<string>().ShouldBe("value1");
        result["Setting2"]!.Get<string>().ShouldBe("value2");
        result.ShouldNotContainKey("Setting3");
    }
}