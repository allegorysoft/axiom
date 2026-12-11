using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Setting;

public class ConfigurationSettingValueContributorTests
{
    protected ConfigurationSettingValueContributor Contributor { get; }
    protected IConfiguration Configuration { get; }

    public ConfigurationSettingValueContributorTests()
    {
        var dictionary = new Dictionary<string, string?>
        {
            ["Axiom:Settings:SimpleSetting"] = "simple-value",
            ["Axiom:Settings:IntSetting"] = "42",
            ["Axiom:Settings:BoolSetting"] = "true",
            ["Axiom:Settings:ComplexSetting:Host"] = "smtp.example.com",
            ["Axiom:Settings:ComplexSetting:Port"] = "587",
            ["Axiom:Settings:ComplexSetting:UseSsl"] = "true",
            ["Axiom:Settings:ComplexSetting:Child:ChildName"] = "child",
            ["Axiom:Settings:ComplexSetting:Child:ChildPort"] = "123",
            ["Axiom:Settings:ArraySetting:0"] = "item1",
            ["Axiom:Settings:ArraySetting:1"] = "item2",
            ["Axiom:Settings:ArraySetting:2"] = "item3",
            ["Axiom:Settings:EmptySetting"] = ""
        };

        Configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(dictionary)
            .Build();

        Contributor = new ConfigurationSettingValueContributor(Configuration);
    }

    [Fact]
    public void ShouldExposeCorrectProperties()
    {
        Contributor.Name.ShouldBe(ISettingValueContributor.Configuration);
        Contributor.IsEncrypted.ShouldBeFalse();
    }

    [Fact]
    public async Task ShouldReturnSimpleStringValue()
    {
        var definition = new SettingDefinition("SimpleSetting");

        var result = await Contributor.FindAsync(definition);

        result.ShouldNotBeNull();
        result.Get<string>().ShouldBe("simple-value");
    }

    [Fact]
    public async Task ShouldReturnIntValue()
    {
        var definition = new SettingDefinition("IntSetting");

        var result = await Contributor.FindAsync(definition);

        result.ShouldNotBeNull();
        result!.Get<int>().ShouldBe(42);
    }

    [Fact]
    public async Task ShouldReturnBoolValue()
    {
        var definition = new SettingDefinition("BoolSetting");

        var result = await Contributor.FindAsync(definition);

        result.ShouldNotBeNull();
        result!.Get<bool>().ShouldBeTrue();
    }

    [Fact]
    public async Task ShouldReturnComplexObject()
    {
        var definition = new SettingDefinition("ComplexSetting");

        var result = await Contributor.FindAsync(definition);

        result.ShouldNotBeNull();
        var obj = result!.Get<TestSmtpSetting>();
        obj.Host.ShouldBe("smtp.example.com");
        obj.Port.ShouldBe(587);
        obj.UseSsl.ShouldBeTrue();
        obj.Child.ChildName.ShouldBe("child");
        obj.Child.ChildPort.ShouldBe(123);
    }

    [Fact]
    public async Task ShouldReturnArray()
    {
        var definition = new SettingDefinition("ArraySetting");

        var result = await Contributor.FindAsync(definition);

        result.ShouldNotBeNull();
        var array = result!.Get<string[]>();
        array.ShouldBe(["item1", "item2", "item3"]);
    }

    [Fact]
    public async Task ShouldReturnNullForMissingSetting()
    {
        var definition = new SettingDefinition("NonExistentSetting");

        var result = await Contributor.FindAsync(definition);

        result.ShouldBeNull();
    }

    [Fact]
    public async Task ShouldReturnValuesForMultipleSettings()
    {
        var definitions = new[]
        {
            new SettingDefinition("SimpleSetting"),
            new SettingDefinition("IntSetting"),
            new SettingDefinition("NonExistent")
        };

        var result = await Contributor.FindAsync(definitions);

        result.Count.ShouldBe(2);
        result["SimpleSetting"].ShouldNotBeNull();
        result["SimpleSetting"].Get<string>().ShouldBe("simple-value");
        result["IntSetting"].Get<int>().ShouldBe(42);
        result.ShouldNotContainKey("NonExistent");
    }

    [Fact]
    public async Task ShouldCacheValues()
    {
        var definition = new SettingDefinition("SimpleSetting");

        var result1 = await Contributor.FindAsync(definition);
        var result2 = await Contributor.FindAsync(definition);

        result1.ShouldBeSameAs(result2); // Same SettingValue instance
    }

    [Fact]
    public async Task ShouldReturnValueWithIdentifier()
    {
        var definition = new SettingDefinition("SimpleSetting");

        var result = await Contributor.FindAsync(definition, SettingValueIdentifier.User("user-123"));

        result.ShouldNotBeNull();
        result.Get<string>().ShouldBe("simple-value");
    }

    [Fact]
    public async Task ShouldReturnValuesForMultipleSettingsWithIdentifier()
    {
        var definitions = new[]
        {
            new SettingDefinition("SimpleSetting"),
            new SettingDefinition("IntSetting"),
            new SettingDefinition("NonExistent")
        };

        var result = await Contributor.FindAsync(
            definitions,
            SettingValueIdentifier.Tenant(Guid.NewGuid()));

        result.Count.ShouldBe(2);
        result["SimpleSetting"].Get<string>().ShouldBe("simple-value");
        result["IntSetting"].Get<int>().ShouldBe(42);
        result.ShouldNotContainKey("NonExistent");
    }
}

file class TestSmtpSetting
{
    public string Host { get; set; } = "";
    public int Port { get; set; }
    public bool UseSsl { get; set; }
    public TestChildSetting Child { get; set; } = new();
}

file class TestChildSetting
{
    public string ChildName { get; set; } = "";
    public int ChildPort { get; set; }
}