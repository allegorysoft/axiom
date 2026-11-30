using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;

namespace Allegory.Axiom.Setting;

public abstract class SettingValueContributorBase(ISettingValueStore store) : ISettingValueContributor
{
    public abstract string Name { get; }
    protected ISettingValueStore Store { get; } = store;

    public virtual async ValueTask<SettingValue?> FindAsync(SettingDefinition definition)
    {
        var key = await GetKeyAsync(definition);

        if (key == null)
        {
            return null;
        }

        return await Store.FindAsync(definition.Name, new SettingValueIdentifier(Name, key));
    }

    public virtual async ValueTask<ImmutableDictionary<string, SettingValue>> FindAsync(
        IReadOnlyCollection<SettingDefinition> definitions)
    {
        var key = await GetKeyAsync(definitions);

        if (key == null)
        {
            return  ImmutableDictionary<string, SettingValue>.Empty;
        }

        return await Store.FindAsync(
            definitions.Select(x => x.Name),
            new SettingValueIdentifier(Name, key));
    }

    protected abstract ValueTask<string?> GetKeyAsync(params IReadOnlyCollection<SettingDefinition> definitions);
}