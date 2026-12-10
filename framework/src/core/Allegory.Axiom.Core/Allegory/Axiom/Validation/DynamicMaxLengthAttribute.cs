using System;
using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Text.Json;

namespace Allegory.Axiom.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public class DynamicMaxLengthAttribute : MaxLengthAttribute
{
    private static readonly FieldInfo LengthField =
        typeof(MaxLengthAttribute).GetField(
            "<Length>k__BackingField",
            BindingFlags.Instance | BindingFlags.NonPublic)
        ?? throw new InvalidOperationException(
            "MaxLengthAttribute backing field was not found.");

    public DynamicMaxLengthAttribute(Type sourceType, string propertyName)
    {
        ArgumentNullException.ThrowIfNull(sourceType);
        ArgumentException.ThrowIfNullOrWhiteSpace(propertyName);

        var property = sourceType.GetProperty(propertyName, BindingFlags.Public | BindingFlags.Static)
                       ?? throw new ArgumentException($"Static property '{propertyName}' was not found.",
                           nameof(propertyName));

        if (property.PropertyType != typeof(int) ||
            property.GetMethod is not {IsPublic: true, IsStatic: true})
        {
            throw new ArgumentException(
                $"Property '{propertyName}' must be a public static int property.",
                nameof(propertyName));
        }

        var length = (int) property.GetValue(null)!;

        if (length < 0)
        {
            throw new ArgumentOutOfRangeException(propertyName);
        }

        LengthField.SetValue(this, length);
    }

    public override bool IsValid(object? value)
    {
        if (value is JsonElement jsonElement)
        {
            return jsonElement.GetRawText().Length <= Length;
        }

        return base.IsValid(value);
    }
}

public class DynamicMaxLengthAttribute<T>(
    string propertyName) :
    DynamicMaxLengthAttribute(typeof(T), propertyName);