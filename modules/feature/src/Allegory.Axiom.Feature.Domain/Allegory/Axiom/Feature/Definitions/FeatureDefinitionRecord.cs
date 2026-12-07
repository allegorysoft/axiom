using System;
using Allegory.Axiom.Domain.Entities;

namespace Allegory.Axiom.Feature;

public class FeatureDefinitionRecord : AggregateRoot<Guid>
{
    public const int MaxNameLength = 128;
    public const int MaxDefaultValue = 1_000;

    protected FeatureDefinitionRecord() { }

    public FeatureDefinitionRecord(
        string name,
        FeatureValue? defaultValue = null,
        bool isPublic = false)
    {
        SetName(name);
        SetDefaultValue(defaultValue);

        IsPublic = isPublic;
    }

    public string Name { get; protected set; } = null!;
    public string? DefaultValue { get; protected set; }
    public bool IsPublic { get; set; }

    public void SetName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(name.Length, MaxNameLength);

        Name = name;
    }

    public void SetDefaultValue(FeatureValue? defaultValue)
    {
        if (defaultValue == null)
        {
            DefaultValue = null;
            return;
        }

        DefaultValue = defaultValue.Value.GetRawText();
        ArgumentOutOfRangeException.ThrowIfGreaterThan(DefaultValue.Length, MaxDefaultValue);
    }
}