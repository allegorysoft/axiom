using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;

namespace Allegory.Axiom.Setting;

public class GlobalSettingValueContributor(ISettingValueStore store) : ISettingValueContributor
{
    public string Name => ISettingValueContributor.Global;
    protected ISettingValueStore Store { get; } = store;

    public virtual ValueTask<SettingValue?> FindAsync(SettingDefinition definition)
    {
        return Store.FindAsync(definition.Name, SettingValueIdentifier.Global);
    }

    public virtual ValueTask<ImmutableDictionary<string, SettingValue>> FindAsync(
        IReadOnlyCollection<SettingDefinition> definitions)
    {
        return Store.FindAsync(definitions.Select(x => x.Name), SettingValueIdentifier.Global);
    }

    public virtual ValueTask<SettingValue?> FindAsync(SettingDefinition definition, SettingValueIdentifier identifier)
    {
        return FindAsync(definition);
    }

    public virtual ValueTask<ImmutableDictionary<string, SettingValue>> FindAsync(
        IReadOnlyCollection<SettingDefinition> definitions,
        SettingValueIdentifier identifier)
    {
        return FindAsync(definitions);
    }
}