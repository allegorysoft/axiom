using System.Collections.Generic;
using System.Collections.Immutable;
using Allegory.Axiom.MultiTenancy;

namespace Allegory.Axiom.Permission;

public class PermissionDefinition(
    string name,
    PermissionGroupDefinition group,
    PermissionDefinition? parent = null,
    KeyValuePair<string, string>? displayName = null,
    TenancySide tenancySide = TenancySide.Hybrid,
    ImmutableSortedSet<string>? policies = null,
    bool isEnabled = true)
{
    public string Name { get; } = name;
    public PermissionGroupDefinition Group { get; } = group;
    public PermissionDefinition? Parent { get; } = parent;
    public IReadOnlyList<PermissionDefinition> Children { get; internal set; } = ImmutableList<PermissionDefinition>.Empty;
    public KeyValuePair<string, string>? DisplayName { get; } = displayName;
    public TenancySide TenancySide { get; } = tenancySide;
    public ImmutableSortedSet<string> Policies { get; } = policies ?? ImmutableSortedSet<string>.Empty;
    public bool IsEnabled { get; } = isEnabled;
}
