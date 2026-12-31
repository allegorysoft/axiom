using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Allegory.Axiom.MultiTenancy;

namespace Allegory.Axiom.Permission;

public class PermissionDefinitionBuilder(
    string name,
    KeyValuePair<string, string>? displayName,
    TenancySide tenancySide,
    HashSet<string>? policies,
    bool isEnabled)
{
    public string Name { get; } = name;
    public List<PermissionDefinitionBuilder> Children { get; set; } = [];
    public KeyValuePair<string, string>? DisplayName { get; set; } = displayName;
    public TenancySide TenancySide { get; set; } = tenancySide;
    public HashSet<string> Policies { get; set; } = policies ?? [];
    public bool IsEnabled { get; set; } = isEnabled;

    public PermissionDefinitionBuilder AddChild(
        string name,
        KeyValuePair<string, string>? displayName = null,
        TenancySide tenancySide = TenancySide.Hybrid,
        HashSet<string>? policies = null,
        bool isEnabled = true)
    {
        var child = new PermissionDefinitionBuilder(
            name,
            displayName,
            tenancySide,
            policies,
            isEnabled);
        Children.Add(child);
        return child;
    }

    internal PermissionDefinition ToDefinition(
        PermissionGroupDefinition group,
        PermissionDefinition? parent)
    {
        var definition = new PermissionDefinition(
            Name,
            group,
            parent,
            DisplayName,
            TenancySide,
            Policies.ToImmutableSortedSet(StringComparer.Ordinal),
            IsEnabled);

        if (Children.Count > 0)
        {
            definition.Children = Children
                .Select(child => child.ToDefinition(group, definition))
                .ToImmutableList();
        }

        return definition;
    }
}