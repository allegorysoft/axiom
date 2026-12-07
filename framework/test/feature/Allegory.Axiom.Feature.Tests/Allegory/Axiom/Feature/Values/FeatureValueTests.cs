using System;
using System.Text.Json;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Feature;

public class FeatureValueTests
{
    [Fact]
    public void ShouldCreate()
    {
        var value = FeatureValue.Create("test-value");

        value.Value.ValueKind.ShouldBe(JsonValueKind.String);
        value.Value.GetString().ShouldBe("test-value");
    }

    [Fact]
    public void ShouldDeserializeString()
    {
        var value = FeatureValue.Create("hello world");

        value.Get<string>().ShouldBe("hello world");
    }

    [Fact]
    public void ShouldDeserializeInt()
    {
        var value = FeatureValue.Create(42);

        value.Get<int>().ShouldBe(42);
    }

    [Fact]
    public void ShouldDeserializeBool()
    {
        var value = FeatureValue.Create(true);

        value.Get<bool>().ShouldBeTrue();
    }

    [Fact]
    public void ShouldDeserializeArray()
    {
        var value = FeatureValue.Create(new[] {1, 2, 3});

        value.Get<int[]>().ShouldBe([1, 2, 3]);
    }

    [Fact]
    public void ShouldDeserializeComplexObject()
    {
        var value = FeatureValue.Create(new TestObject {Name = "Test", Value = 123});

        var result = value.Get<TestObject>();

        result.Name.ShouldBe("Test");
        result.Value.ShouldBe(123);
    }

    [Fact]
    public void ShouldDeserializeEnumFromString()
    {
        var value = FeatureValue.Create("Value2");

        value.Get<TestEnum>().ShouldBe(TestEnum.Value2);
    }

    [Fact]
    public void ShouldCacheDeserializedObject()
    {
        var value = FeatureValue.Create("cached-value");

        var first = value.Get<string>();
        var second = value.Get<string>();

        first.ShouldBeSameAs(second);
    }

    [Fact]
    public void ShouldThrowWhenDeserializeToWrongType()
    {
        var value = FeatureValue.Create("not-a-number");

        value.Get<string>().ShouldBe("not-a-number");

        Should.Throw<InvalidOperationException>(() => value.Get<int>());
    }

    [Fact]
    public void ShouldHandleNumberFromString()
    {
        var value = FeatureValue.Create("123");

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