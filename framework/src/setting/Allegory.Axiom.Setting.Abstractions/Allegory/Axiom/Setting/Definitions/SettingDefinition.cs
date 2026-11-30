using System.Collections.Immutable;
using System.ComponentModel;
using System.Text.Json;

namespace Allegory.Axiom.Setting;

[ImmutableObject(true)]
public sealed class SettingDefinition(
    string name,
    SettingValue? defaultValue = null,
    bool isPublic = false,
    bool isEncrypted = false,
    ImmutableSortedSet<string>? contributors = null)
{
    public string Name { get; } = name;
    public SettingValue? DefaultValue { get; } = defaultValue;
    public bool IsPublic { get; } = isPublic;
    public bool IsEncrypted { get; } = isEncrypted;
    public ImmutableSortedSet<string> Contributors { get; } = contributors ?? ImmutableSortedSet<string>.Empty;

    public static SettingDefinition Create<T>(
        string name,
        T defaultValue,
        bool isPublic = false,
        bool isEncrypted = false,
        ImmutableSortedSet<string>? contributors = null)
    {
        return new SettingDefinition(
            name,
            new SettingValue(JsonSerializer.SerializeToElement(defaultValue)),
            isPublic,
            isEncrypted,
            contributors);
    }

    public SettingDefinition Clone(
        SettingValue? defaultValue = null,
        bool? isPublic = null,
        bool? isEncrypted = null,
        ImmutableSortedSet<string>? contributors = null)
    {
        return new SettingDefinition(
            Name,
            defaultValue ?? DefaultValue,
            isPublic ?? IsPublic,
            isEncrypted ?? IsEncrypted,
            contributors ?? Contributors);
    }

    public SettingDefinition Clone<T>(
        T defaultValue,
        bool? isPublic = null,
        bool? isEncrypted = null,
        ImmutableSortedSet<string>? contributors = null)
    {
        return new SettingDefinition(
            Name,
            new SettingValue(JsonSerializer.SerializeToElement(defaultValue)),
            isPublic ?? IsPublic,
            isEncrypted ?? IsEncrypted,
            contributors ?? Contributors);
    }
}