using System;
using System.Text.Json;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Setting.Values;

public class SettingValueTests
{
    [Fact]
    public void ShouldCreateFromJsonElement()
    {
        var element = JsonSerializer.SerializeToElement("test-value");
        var value = new SettingValue(element);

        value.Value.ValueKind.ShouldBe(JsonValueKind.String);
        value.Value.GetString().ShouldBe("test-value");
    }

    [Fact]
    public void ShouldDeserializeString()
    {
        var element = JsonSerializer.SerializeToElement("hello world");
        var value = new SettingValue(element);

        value.Get<string>().ShouldBe("hello world");
    }

    [Fact]
    public void ShouldDeserializeInt()
    {
        var element = JsonSerializer.SerializeToElement(42);
        var value = new SettingValue(element);

        value.Get<int>().ShouldBe(42);
    }

    [Fact]
    public void ShouldDeserializeBool()
    {
        var element = JsonSerializer.SerializeToElement(true);
        var value = new SettingValue(element);

        value.Get<bool>().ShouldBeTrue();
    }

    [Fact]
    public void ShouldDeserializeArray()
    {
        var element = JsonSerializer.SerializeToElement(new[] { 1, 2, 3 });
        var value = new SettingValue(element);

        value.Get<int[]>().ShouldBe([1, 2, 3]);
    }
    
    [Fact]
    public void ShouldDeserializeComplexObject()
    {
        var obj = new TestObject {Name = "Test", Value = 123};
        var element = JsonSerializer.SerializeToElement(obj);
        var value = new SettingValue(element);

        var result = value.Get<TestObject>();

        result.Name.ShouldBe("Test");
        result.Value.ShouldBe(123);
    }

    [Fact]
    public void ShouldDeserializeEnumFromString()
    {
        var element = JsonSerializer.SerializeToElement("Value2");
        var value = new SettingValue(element);

        value.Get<TestEnum>().ShouldBe(TestEnum.Value2);
    }

    [Fact]
    public void ShouldCacheDeserializedObject()
    {
        var element = JsonSerializer.SerializeToElement("cached-value");
        var value = new SettingValue(element);

        var first = value.Get<string>();
        var second = value.Get<string>();

        first.ShouldBeSameAs(second);
    }

    [Fact]
    public void ShouldThrowWhenDeserializeToWrongType()
    {
        var element = JsonSerializer.SerializeToElement("not-a-number");
        var value = new SettingValue(element);

        value.Get<string>().ShouldBe("not-a-number");

        Should.Throw<InvalidOperationException>(() => value.Get<int>());
    }

    [Fact]
    public void ShouldHandleNumberFromString()
    {
        var element = JsonSerializer.SerializeToElement("123");
        var value = new SettingValue(element);

        value.Get<int>().ShouldBe(123);
    }
}

file class TestObject
{
    public string Name { get; set; } = "";
    public int Value { get; set; }
}

file enum TestEnum
{
    Value1,
    Value2,
    Value3
}