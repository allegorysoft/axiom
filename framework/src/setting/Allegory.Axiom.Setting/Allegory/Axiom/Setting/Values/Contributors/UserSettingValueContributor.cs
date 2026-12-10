using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Security.Principal;
using System.Threading.Tasks;
using Allegory.Axiom.Security.Principal;

namespace Allegory.Axiom.Setting;

public class UserSettingValueContributor(
    ISettingValueStore store,
    IPrincipalAccessor principalAccessor) :
    ISettingValueContributor
{
    public string Name => ISettingValueContributor.User;

    protected ISettingValueStore Store { get; } = store;
    protected IPrincipalAccessor PrincipalAccessor { get; } = principalAccessor;

    public virtual async ValueTask<SettingValue?> FindAsync(SettingDefinition definition)
    {
        var key = await GetKeyAsync(definition);

        if (key == null)
        {
            return null;
        }

        return await Store.FindAsync(
            definition.Name,
            SettingValueIdentifier.User(key));
    }

    public virtual async ValueTask<ImmutableDictionary<string, SettingValue>> FindAsync(
        IReadOnlyCollection<SettingDefinition> definitions)
    {
        var key = await GetKeyAsync(definitions);

        if (key == null)
        {
            return ImmutableDictionary<string, SettingValue>.Empty;
        }

        return await Store.FindAsync(
            definitions.Select(x => x.Name),
            SettingValueIdentifier.User(key));
    }

    protected ValueTask<string?> GetKeyAsync(params IReadOnlyCollection<SettingDefinition> definition)
    {
        return ValueTask.FromResult(PrincipalAccessor.Current?.Identity?.FindNameIdentifier());
    }
}