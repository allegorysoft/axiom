using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Threading.Tasks;

namespace Allegory.Axiom.Setting;

internal sealed class DefaultSettingValueContributor : ISettingValueContributor
{
    public const string ContributorName = "D";

    public string Name => ContributorName;
    public bool IsEncrypted => false;

    public ConcurrentDictionary<SettingDefinition, SettingValue?> Values { get; } = new();

    public ValueTask<SettingValue?> FindAsync(SettingDefinition definition)
    {
        return new ValueTask<SettingValue?>(GetValue(definition));
    }

    public ValueTask<ImmutableDictionary<string, SettingValue>> FindAsync(
        IEnumerable<SettingDefinition> definitions)
    {
        var builder = ImmutableDictionary.CreateBuilder<string, SettingValue>();

        foreach (var definition in definitions)
        {
            var value = GetValue(definition);
            if (value is not null)
            {
                builder.Add(definition.Name, value);
            }
        }

        return new ValueTask<ImmutableDictionary<string, SettingValue>>(builder.ToImmutable());
    }

    private SettingValue? GetValue(SettingDefinition definition)
    {
        return Values.GetOrAdd(
            definition,
            static d => d.DefaultValue.HasValue
                ? new SettingValue(d.DefaultValue.Value)
                : null);
    }
}