using System;
using System.Text.Json;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Setting;

public class SettingValueTests
{
    [Fact]
    public void ShouldCreate()
    {
        var value = SettingValue.Create("test-value");

        value.Value.ValueKind.ShouldBe(JsonValueKind.String);
        value.Value.GetString().ShouldBe("test-value");
    }

    [Fact]
    public void ShouldDeserializeString()
    {
        var value = SettingValue.Create("hello world");

        value.Get<string>().ShouldBe("hello world");
    }

    [Fact]
    public void ShouldDeserializeInt()
    {
        var value = SettingValue.Create(42);

        value.Get<int>().ShouldBe(42);
    }

    [Fact]
    public void ShouldDeserializeBool()
    {
        var value = SettingValue.Create(true);

        value.Get<bool>().ShouldBeTrue();
    }

    [Fact]
    public void ShouldDeserializeArray()
    {
        var value = SettingValue.Create(new[] {1, 2, 3});

        value.Get<int[]>().ShouldBe([1, 2, 3]);
    }

    [Fact]
    public void ShouldDeserializeComplexObject()
    {
        var value = SettingValue.Create(new TestObject {Name = "Test", Value = 123});

        var result = value.Get<TestObject>();

        result.Name.ShouldBe("Test");
        result.Value.ShouldBe(123);
    }

    [Fact]
    public void ShouldDeserializeEnumFromString()
    {
        var value = SettingValue.Create("Value2");

        value.Get<TestEnum>().ShouldBe(TestEnum.Value2);
    }

    [Fact]
    public void ShouldCacheDeserializedObject()
    {
        var value = SettingValue.Create("cached-value");

        var first = value.Get<string>();
        var second = value.Get<string>();

        first.ShouldBeSameAs(second);
    }

    [Fact]
    public void ShouldThrowWhenDeserializeToWrongType()
    {
        var value = SettingValue.Create("not-a-number");

        value.Get<string>().ShouldBe("not-a-number");

        Should.Throw<InvalidOperationException>(() => value.Get<int>());
    }

    [Fact]
    public void ShouldHandleNumberFromString()
    {
        var value = SettingValue.Create("123");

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