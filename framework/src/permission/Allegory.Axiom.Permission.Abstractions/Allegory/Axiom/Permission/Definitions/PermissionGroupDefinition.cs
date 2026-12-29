using System.Collections.Generic;
using System.Collections.Immutable;
using Allegory.Axiom.MultiTenancy;

namespace Allegory.Axiom.Permission;

public class PermissionGroupDefinition
{
    private readonly List<PermissionDefinition> _permissions = [];

    public PermissionGroupDefinition(
        string name,
        KeyValuePair<string, string>? displayName = null,
        ImmutableSortedSet<string>? policies = null)
    {
        Name = name;
        DisplayName = displayName;
        Permissions = _permissions.AsReadOnly();
        Policies = policies ?? ImmutableSortedSet<string>.Empty;
    }

    public string Name { get; }
    public KeyValuePair<string, string>? DisplayName { get; set; }
    public IReadOnlyList<PermissionDefinition> Permissions { get; }
    public ImmutableSortedSet<string> Policies { get; set; }

    public PermissionDefinition AddPermission(
        string name,
        KeyValuePair<string, string>? displayName = null,
        TenancySide tenancySide = TenancySide.Hybrid,
        ImmutableSortedSet<string>? policies = null,
        bool isEnabled = true)
    {
        var permission = new PermissionDefinition(name, this, displayName, tenancySide, policies, isEnabled);
        _permissions.Add(permission);
        return permission;
    }
}