using System;
using System.Threading.Tasks;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Setting;

public class GlobalSettingValueContributorTests
{
    protected MockSettingValueStore Store { get; }
    protected ISettingValueContributor Contributor { get; }

    public GlobalSettingValueContributorTests()
    {
        Store = new MockSettingValueStore();
        Contributor = new GlobalSettingValueContributor(Store);
    }

    [Fact]
    public void ShouldExposeCorrectProperties()
    {
        Contributor.Name.ShouldBe(ISettingValueContributor.Global);
        Contributor.IsEncrypted.ShouldBeTrue();
    }

    [Fact]
    public async Task ShouldReturnValueFromStore()
    {
        var definition = new SettingDefinition("TestSetting");

        await Store.SetAsync(
            "TestSetting",
            SettingValueIdentifier.Global,
            SettingValue.Create("global-value"));

        var result = await Contributor.FindAsync(definition);

        result.ShouldNotBeNull();
        result!.Get<string>().ShouldBe("global-value");
    }

    [Fact]
    public async Task ShouldReturnNullWhenStoreHasNoValue()
    {
        var definition = new SettingDefinition("TestSetting");

        var result = await Contributor.FindAsync(definition);

        result.ShouldBeNull();
    }

    [Fact]
    public async Task ShouldReturnValuesForMultipleSettings()
    {
        var definitions = new[]
        {
            new SettingDefinition("Setting1"),
            new SettingDefinition("Setting2"),
            new SettingDefinition("Setting3")
        };

        await Store.SetAsync("Setting1", SettingValueIdentifier.Global, SettingValue.Create("value1"));
        await Store.SetAsync("Setting3", SettingValueIdentifier.Global, SettingValue.Create("value3"));

        var result = await Contributor.FindAsync(definitions);

        result.Count.ShouldBe(2);
        result["Setting1"]!.Get<string>().ShouldBe("value1");
        result["Setting3"]!.Get<string>().ShouldBe("value3");
        result.ShouldNotContainKey("Setting2");
    }

    [Fact]
    public async Task ShouldUseGlobalIdentifier()
    {
        var definition = new SettingDefinition("TestSetting");

        await Store.SetAsync(
            "TestSetting",
            SettingValueIdentifier.User("user-123"),
            SettingValue.Create("user-value"));

        var result = await Contributor.FindAsync(definition);

        result.ShouldBeNull();
    }

    [Fact]
    public async Task ShouldReturnValueWithIdentifier()
    {
        var definition = new SettingDefinition("TestSetting");

        await Store.SetAsync(
            "TestSetting",
            SettingValueIdentifier.Global,
            SettingValue.Create("global-value"));

        var result = await Contributor.FindAsync(definition, SettingValueIdentifier.User("user-123"));

        result.ShouldNotBeNull();
        result!.Get<string>().ShouldBe("global-value");
    }

    [Fact]
    public async Task ShouldReturnValuesForMultipleSettingsWithIdentifier()
    {
        var definitions = new[]
        {
            new SettingDefinition("Setting1"),
            new SettingDefinition("Setting2"),
            new SettingDefinition("Setting3")
        };

        await Store.SetAsync("Setting1", SettingValueIdentifier.Global, SettingValue.Create("value1"));
        await Store.SetAsync("Setting3", SettingValueIdentifier.Global, SettingValue.Create("value3"));

        var result = await Contributor.FindAsync(
            definitions,
            SettingValueIdentifier.Tenant(Guid.NewGuid()));

        result.Count.ShouldBe(2);
        result["Setting1"]!.Get<string>().ShouldBe("value1");
        result["Setting3"]!.Get<string>().ShouldBe("value3");
        result.ShouldNotContainKey("Setting2");
    }
}