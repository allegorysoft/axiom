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
        IEnumerable<SettingDefinition> definitions)
    {
        var definitionList = definitions as IReadOnlyCollection<SettingDefinition> ?? definitions.ToArray();

        var key = await GetKeyAsync(definitionList);

        if (key == null)
        {
            return  ImmutableDictionary<string, SettingValue>.Empty;
        }

        return await Store.FindAsync(
            definitionList.Select(x => x.Name),
            new SettingValueIdentifier(Name, key));
    }

    protected abstract ValueTask<string?> GetKeyAsync(params IReadOnlyCollection<SettingDefinition> definitions);
}