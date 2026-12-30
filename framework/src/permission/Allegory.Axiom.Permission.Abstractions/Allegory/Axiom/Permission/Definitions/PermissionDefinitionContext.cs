using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

namespace Allegory.Axiom.Permission;

public class PermissionDefinitionContext
{
    public Dictionary<string, PermissionGroupDefinition> Groups { get; } = new();

    public void AddGroup(params IEnumerable<PermissionGroupDefinition> groups)
    {
        foreach (var group in groups)
        {
            Groups.Add(group.Name, group);
        }
    }

    public PermissionGroupDefinition AddGroup(
        string name,
        KeyValuePair<string, string>? displayName = null,
        ImmutableSortedSet<string>? policies = null)
    {
        var group = new PermissionGroupDefinition(name, displayName, policies);
        Groups.Add(group.Name, group);
        return group;
    }

    public PermissionDefinition? FindPermission(string name)
    {
        return Groups.SelectMany(g => g.Value.Permissions).SingleOrDefault(p => p.Name == name);
    }
}