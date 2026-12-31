using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Allegory.Axiom.MultiTenancy;

namespace Allegory.Axiom.Permission;

public class PermissionGroupDefinitionBuilder(
    string name,
    KeyValuePair<string, string>? displayName = null,
    HashSet<string>? policies = null)
{
    public string Name { get; } = name;
    public KeyValuePair<string, string>? DisplayName { get; set; } = displayName;
    public List<PermissionDefinitionBuilder> Permissions { get; set; } = [];
    public HashSet<string> Policies { get; set; } = policies ?? [];

    public PermissionDefinitionBuilder AddPermission(
        string name,
        KeyValuePair<string, string>? displayName = null,
        TenancySide tenancySide = TenancySide.Hybrid,
        HashSet<string>? policies = null,
        bool isEnabled = true)
    {
        var permission = new PermissionDefinitionBuilder(
            name,
            displayName,
            tenancySide,
            policies,
            isEnabled);

        Permissions.Add(permission);

        return permission;
    }

    public PermissionGroupDefinition ToDefinition()
    {
        var group = new PermissionGroupDefinition(
            Name,
            DisplayName,
            Policies.ToImmutableSortedSet(StringComparer.Ordinal));

        group.Permissions = Permissions
            .Select(permission => permission.ToDefinition(group, parent: null))
            .ToImmutableList();

        return group;
    }
}