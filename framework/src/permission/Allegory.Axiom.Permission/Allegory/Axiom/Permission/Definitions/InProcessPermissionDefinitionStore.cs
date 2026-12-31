using System.Collections.Immutable;
using System.Threading.Tasks;
using Allegory.Axiom.DependencyInjection;

namespace Allegory.Axiom.Permission;

[Dependency(Strategy = RegistrationStrategy.TryAdd)]
public class InProcessPermissionDefinitionStore(
    IPermissionDefinitionProvider provider) :
    IPermissionDefinitionStore, ISingletonService
{
    protected IPermissionDefinitionProvider Provider { get; } = provider;

    public virtual ValueTask<ImmutableArray<PermissionGroupDefinition>> GetGroupListAsync()
    {
        return ValueTask.FromResult(Provider.Groups.Values);
    }

    public virtual ValueTask<PermissionGroupDefinition?> FindGroupAsync(string name)
    {
        Provider.Groups.TryGetValue(name, out var value);
        return ValueTask.FromResult(value);
    }

    public virtual ValueTask<ImmutableArray<PermissionDefinition>> GetPermissionListAsync()
    {
        return ValueTask.FromResult(Provider.Permissions.Values);
    }

    public virtual ValueTask<PermissionDefinition?> FindPermissionAsync(string name)
    {
        Provider.Permissions.TryGetValue(name, out var value);
        return ValueTask.FromResult(value);
    }
}