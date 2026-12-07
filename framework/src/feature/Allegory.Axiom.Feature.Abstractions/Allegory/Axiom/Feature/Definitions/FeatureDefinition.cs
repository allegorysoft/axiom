using System.ComponentModel;

namespace Allegory.Axiom.Feature;

[ImmutableObject(true)]
public sealed class FeatureDefinition(
    string name,
    FeatureValue? defaultValue = null,
    bool isPublic = false)
{
    public string Name { get; } = name;
    public FeatureValue? DefaultValue { get; } = defaultValue;
    public bool IsPublic { get; } = isPublic;

    public static FeatureDefinition Create<T>(
        string name,
        T defaultValue,
        bool isPublic = false)
    {
        return new FeatureDefinition(
            name,
            FeatureValue.Create(defaultValue),
            isPublic);
    }

    public FeatureDefinition Clone(
        FeatureValue? defaultValue = null,
        bool? isPublic = null)
    {
        return new FeatureDefinition(
            Name,
            defaultValue ?? DefaultValue,
            isPublic ?? IsPublic);
    }

    public FeatureDefinition Clone<T>(
        T defaultValue,
        bool? isPublic = null)
    {
        return new FeatureDefinition(
            Name,
            FeatureValue.Create(defaultValue),
            isPublic ?? IsPublic);
    }
}