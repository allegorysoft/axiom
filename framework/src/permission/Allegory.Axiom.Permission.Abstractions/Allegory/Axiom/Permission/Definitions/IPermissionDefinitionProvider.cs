using System.Collections.Frozen;

namespace Allegory.Axiom.Permission;

public interface IPermissionDefinitionProvider
{
    FrozenDictionary<string, PermissionGroupDefinition> Groups { get; }
    FrozenDictionary<string, PermissionDefinition> Permissions { get; }
}