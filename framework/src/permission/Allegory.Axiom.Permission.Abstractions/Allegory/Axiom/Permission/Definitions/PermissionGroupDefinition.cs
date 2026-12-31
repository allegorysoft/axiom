using System.Collections.Generic;
using System.Collections.Immutable;

namespace Allegory.Axiom.Permission;

public class PermissionGroupDefinition(
    string name,
    KeyValuePair<string, string>? displayName = null,
    ImmutableSortedSet<string>? policies = null)
{
    public string Name { get; } = name;
    public KeyValuePair<string, string>? DisplayName { get; } = displayName;
    public IReadOnlyList<PermissionDefinition> Permissions { get; internal set; } = ImmutableList<PermissionDefinition>.Empty;
    public ImmutableSortedSet<string> Policies { get; } = policies ?? ImmutableSortedSet<string>.Empty;
}
