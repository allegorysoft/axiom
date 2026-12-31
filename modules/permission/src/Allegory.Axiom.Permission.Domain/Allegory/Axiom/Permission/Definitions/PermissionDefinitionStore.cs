using System.Collections.Immutable;
using System.Threading.Tasks;

namespace Allegory.Axiom.Permission;

public class PermissionDefinitionStore : IPermissionDefinitionStore
{
    public ValueTask<ImmutableArray<PermissionGroupDefinition>> GetGroupListAsync()
    {
        throw new System.NotImplementedException();
    }

    public ValueTask<PermissionGroupDefinition?> FindGroupAsync(string name)
    {
        throw new System.NotImplementedException();
    }

    public ValueTask<ImmutableArray<PermissionDefinition>> GetPermissionListAsync()
    {
        throw new System.NotImplementedException();
    }

    public ValueTask<PermissionDefinition?> FindPermissionAsync(string name)
    {
        throw new System.NotImplementedException();
    }
}