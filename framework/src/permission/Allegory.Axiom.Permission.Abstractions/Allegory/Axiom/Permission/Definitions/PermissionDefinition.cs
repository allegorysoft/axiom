using System.Collections.Generic;
using System.Collections.Immutable;
using Allegory.Axiom.MultiTenancy;

namespace Allegory.Axiom.Permission;

public class PermissionDefinition
{
    private readonly List<PermissionDefinition> _children = [];

    public PermissionDefinition(
        string name,
        PermissionGroupDefinition group,
        KeyValuePair<string, string>? displayName = null,
        TenancySide tenancySide = TenancySide.Hybrid,
        ImmutableSortedSet<string>? policies = null,
        bool isEnabled = true)
    {
        Name = name;
        Group = group;
        DisplayName = displayName;
        TenancySide = tenancySide;
        Policies = policies ?? ImmutableSortedSet<string>.Empty;
        IsEnabled = isEnabled;
        Children = _children.AsReadOnly();
    }

    public string Name { get; }
    public PermissionGroupDefinition Group { get; }
    public PermissionDefinition? Parent { get; internal set; }
    public IReadOnlyList<PermissionDefinition> Children { get; }
    public KeyValuePair<string, string>? DisplayName { get; set; }
    public TenancySide TenancySide { get; set; }
    public ImmutableSortedSet<string> Policies { get; set; }
    public bool IsEnabled { get; set; }

    public PermissionDefinition AddChild(
        string name,
        KeyValuePair<string, string>? displayName = null,
        TenancySide tenancySide = TenancySide.Hybrid,
        ImmutableSortedSet<string>? policies = null,
        bool isEnabled = true)
    {
        var child = new PermissionDefinition(
            name,
            Group,
            displayName,
            tenancySide,
            policies,
            isEnabled)
        {
            Parent = this
        };
        _children.Add(child);
        return child;
    }
}