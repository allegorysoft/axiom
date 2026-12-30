using System.Collections.Frozen;
using System.ComponentModel;

namespace Allegory.Axiom.Permission.Domain.Definitions;

[ImmutableObject(true)]
public sealed record PermissionDefinitionCacheItem(
    FrozenDictionary<string, PermissionGroupDefinition> Groups,
    FrozenDictionary<string, PermissionDefinition> Permissions);