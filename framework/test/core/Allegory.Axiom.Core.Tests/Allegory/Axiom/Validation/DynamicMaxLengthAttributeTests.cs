using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Validation;

public class DynamicMaxLengthAttributeTests
{
    [Fact]
    public void ShouldValidateSourceTypeArgument()
    {
        Should.Throw<ArgumentNullException>(() =>
            new DynamicMaxLengthAttribute(null!, nameof(TestConstants.MaxLength)));
    }

    [Fact]
    public void ShouldValidatePropertyNameArgument()
    {
        Should.Throw<ArgumentException>(() =>
            new DynamicMaxLengthAttribute(typeof(TestConstants), null!));

        Should.Throw<ArgumentException>(() =>
            new DynamicMaxLengthAttribute(typeof(TestConstants), ""));
    }

    [Fact]
    public void ShouldValidateSourceProperty()
    {
        Should.Throw<ArgumentException>(() =>
            new DynamicMaxLengthAttribute(typeof(TestConstants), "Missing"));

        Should.Throw<ArgumentException>(() =>
            new DynamicMaxLengthAttribute(typeof(TestConstants), nameof(TestConstants.InvalidType)));

        Should.Throw<ArgumentException>(() =>
            new DynamicMaxLengthAttribute(typeof(TestConstants), nameof(TestConstants.InstanceProperty)));

        Should.Throw<ArgumentOutOfRangeException>(() =>
            new DynamicMaxLengthAttribute(typeof(TestConstants), nameof(TestConstants.InvalidLength)));
    }

    [Fact]
    public void ShouldUseDynamicLength()
    {
        var attribute = new DynamicMaxLengthAttribute(
            typeof(TestConstants),
            nameof(TestConstants.MaxLength));

        attribute.Length.ShouldBe(5);
        attribute.IsValid("12345").ShouldBeTrue();
        attribute.IsValid("123456").ShouldBeFalse();
        attribute.IsValid(null).ShouldBeTrue();
    }

    [Fact]
    public void ShouldUseCurrentStaticPropertyValue()
    {
        TestConstants.MaxLengthWithGetterSetter = 5;

        var firstAttribute = new DynamicMaxLengthAttribute(
            typeof(TestConstants),
            nameof(TestConstants.MaxLengthWithGetterSetter));

        firstAttribute.Length.ShouldBe(5);

        TestConstants.MaxLengthWithGetterSetter = 10;

        var secondAttribute = new DynamicMaxLengthAttribute(
            typeof(TestConstants),
            nameof(TestConstants.MaxLengthWithGetterSetter));

        secondAttribute.Length.ShouldBe(10);

        firstAttribute.Length.ShouldBe(5);

        firstAttribute.IsValid("123456").ShouldBeFalse();
        secondAttribute.IsValid("123456").ShouldBeTrue();
    }

    [Fact]
    public void ShouldValidateJsonElementRawLength()
    {
        var attribute = new DynamicMaxLengthAttribute(
            typeof(TestConstants),
            nameof(TestConstants.MaxLength));

        using var valid = JsonDocument.Parse("\"123\"");
        using var invalid = JsonDocument.Parse("\"123456\"");

        attribute.IsValid(valid.RootElement).ShouldBeTrue();
        attribute.IsValid(invalid.RootElement).ShouldBeFalse();
    }

    [Fact]
    public void ShouldValidateJsonElementRawLengthForObjects()
    {
        var attribute = new DynamicMaxLengthAttribute(
            typeof(TestConstants),
            nameof(TestConstants.MaxLength));

        using var valid = JsonDocument.Parse("{}");
        using var invalid = JsonDocument.Parse("""{"name":"value"}""");

        attribute.IsValid(valid.RootElement).ShouldBeTrue();
        attribute.IsValid(invalid.RootElement).ShouldBeFalse();
    }

    [Fact]
    public void ShouldInheritMaxLengthAttributeBehavior()
    {
        var attribute = new DynamicMaxLengthAttribute(
            typeof(TestConstants),
            nameof(TestConstants.MaxLength));

        attribute.ShouldBeAssignableTo<MaxLengthAttribute>();
        attribute.IsValid(new[] { 1, 2, 3, 4, 5 }).ShouldBeTrue();
        attribute.IsValid(new[] { 1, 2, 3, 4, 5, 6 }).ShouldBeFalse();
    }

    [Fact]
    public void ShouldSupportGenericAttribute()
    {
        var attribute = new DynamicMaxLengthAttribute<TestConstants>(
            nameof(TestConstants.MaxLength));

        attribute.Length.ShouldBe(5);
        attribute.IsValid("12345").ShouldBeTrue();
        attribute.IsValid("123456").ShouldBeFalse();
    }
}

file class TestConstants
{
    public static int MaxLength => 5;

    public static int MaxLengthWithGetterSetter { get; set; } = 5;

    public static string InvalidType => "5";

    public int InstanceProperty => 5;

    public static int InvalidLength => -2;
}