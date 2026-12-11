using System.Collections.Generic;
using System.Collections.Immutable;
using System.Threading.Tasks;

namespace Allegory.Axiom.Setting;

internal sealed class DefaultSettingValueContributor : ISettingValueContributor
{
    public const string ContributorName = "D";

    public string Name => ContributorName;
    public bool IsEncrypted => false;

    public ValueTask<SettingValue?> FindAsync(SettingDefinition definition)
    {
        return new ValueTask<SettingValue?>(definition.DefaultValue);
    }

    public ValueTask<ImmutableDictionary<string, SettingValue>> FindAsync(
        IReadOnlyCollection<SettingDefinition> definitions)
    {
        var builder = ImmutableDictionary.CreateBuilder<string, SettingValue>();

        foreach (var definition in definitions)
        {
            var value = definition.DefaultValue;
            if (value is not null)
            {
                builder.Add(definition.Name, value);
            }
        }

        return new ValueTask<ImmutableDictionary<string, SettingValue>>(builder.ToImmutable());
    }

    public ValueTask<SettingValue?> FindAsync(SettingDefinition definition, SettingValueIdentifier identifier)
    {
        return FindAsync(definition);
    }

    public ValueTask<ImmutableDictionary<string, SettingValue>> FindAsync(
        IReadOnlyCollection<SettingDefinition> definitions,
        SettingValueIdentifier identifier)
    {
        return FindAsync(definitions);
    }
}