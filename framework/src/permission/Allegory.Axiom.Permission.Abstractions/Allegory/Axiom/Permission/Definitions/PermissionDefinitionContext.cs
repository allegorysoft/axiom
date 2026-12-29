using System.Collections.Generic;

namespace Allegory.Axiom.Permission;

public class PermissionDefinitionContext
{
    public Dictionary<string, PermissionGroupDefinition> Groups { get; } = new();
}