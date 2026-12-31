using System.Collections.Immutable;
using System.Threading.Tasks;

namespace Allegory.Axiom.Permission;

public interface IPermissionDefinitionStore
{
    ValueTask<ImmutableArray<PermissionGroupDefinition>> GetGroupListAsync();
    ValueTask<PermissionGroupDefinition?> FindGroupAsync(string name);
    ValueTask<ImmutableArray<PermissionDefinition>> GetPermissionListAsync();
    ValueTask<PermissionDefinition?> FindPermissionAsync(string name);
}