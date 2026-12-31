using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;

namespace Allegory.Axiom.Permission;

public class PermissionDefinitionContext
{
    public Dictionary<string, PermissionGroupDefinitionBuilder> Groups { get; } = new();

    public PermissionGroupDefinitionBuilder AddGroup(
        string name,
        KeyValuePair<string, string>? displayName = null,
        HashSet<string>? policies = null)
    {
        var group = new PermissionGroupDefinitionBuilder(name, displayName, policies);
        Groups.Add(group.Name, group);
        return group;
    }

    public PermissionDefinitionBuilder? FindPermission(string name)
    {
        return Groups.Values
            .SelectMany(group => group.Permissions)
            .Flatten()
            .SingleOrDefault(permission => permission.Name == name);
    }

    public PermissionDefinitionBuilder MovePermission(string name, string targetGroupName)
    {
        var permission = FindPermission(name) ??
                         throw new InvalidOperationException(
                             $"Cannot move permission '{name}': permission was not found in this context.");

        var sourceGroup = Groups.Values.FirstOrDefault(g => g.Permissions.Contains(permission)) ??
                          throw new InvalidOperationException(
                              $"Cannot move permission '{name}': only root permissions can be moved to a group.");

        if (!Groups.TryGetValue(targetGroupName, out var targetGroup))
        {
            targetGroup = AddGroup(targetGroupName);
        }

        if (ReferenceEquals(sourceGroup, targetGroup))
        {
            return permission;
        }

        sourceGroup.Permissions.Remove(permission);
        targetGroup.Permissions.Add(permission);

        return permission;
    }

    public FrozenDictionary<string, PermissionGroupDefinition> ToDefinition()
    {
        var definedIn = new Dictionary<string, string>();

        foreach (var group in Groups.Values)
        {
            foreach (var permission in group.Permissions.Flatten())
            {
                if (definedIn.TryGetValue(permission.Name, out var existingGroup))
                {
                    throw new InvalidOperationException(
                        $"Duplicate permission definition '{permission.Name}': already defined in group '{existingGroup}'. Permission names must be unique across all groups.");
                }

                definedIn.Add(permission.Name, group.Name);
            }
        }

        return Groups.Values
            .Select(group => group.ToDefinition())
            .ToFrozenDictionary(group => group.Name);
    }

}