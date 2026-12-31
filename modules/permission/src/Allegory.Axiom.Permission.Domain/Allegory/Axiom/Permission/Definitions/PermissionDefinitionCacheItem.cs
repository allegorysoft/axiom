using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading;

namespace Allegory.Axiom.Permission;

[ImmutableObject(true)]
public sealed class PermissionDefinitionCacheItem
{
    private readonly Lazy<FrozenDictionary<string, PermissionGroupDefinition>> _groups;
    private readonly Lazy<FrozenDictionary<string, PermissionDefinition>> _permissions;

    [JsonInclude] private Dictionary<string, PermissionGroupDefinitionBuilder>? _definitions;

    public PermissionDefinitionCacheItem() : this([]) { }

    public PermissionDefinitionCacheItem(Dictionary<string, PermissionGroupDefinitionBuilder> definitions)
    {
        _definitions = definitions;

        _groups = new Lazy<FrozenDictionary<string, PermissionGroupDefinition>>(
            CreateGroups,
            LazyThreadSafetyMode.ExecutionAndPublication);

        _permissions = new Lazy<FrozenDictionary<string, PermissionDefinition>>(
            CreatePermissions,
            LazyThreadSafetyMode.ExecutionAndPublication);
    }

    [JsonIgnore] public FrozenDictionary<string, PermissionGroupDefinition> Groups => _groups.Value;

    [JsonIgnore] public FrozenDictionary<string, PermissionDefinition> Permissions => _permissions.Value;

    private FrozenDictionary<string, PermissionGroupDefinition> CreateGroups()
    {
        if (_definitions is null or {Count: 0})
        {
            _definitions = null;
            return FrozenDictionary<string, PermissionGroupDefinition>.Empty;
        }

        var groups = new Dictionary<string, PermissionGroupDefinition>(_definitions.Count);

        foreach (var groupBuilder in _definitions.Values)
        {
            groups[groupBuilder.Name] = groupBuilder.ToDefinition();
        }

        _definitions = null;

        return groups.ToFrozenDictionary();
    }

    private FrozenDictionary<string, PermissionDefinition> CreatePermissions()
    {
        if (Groups.Count == 0)
        {
            return FrozenDictionary<string, PermissionDefinition>.Empty;
        }

        var permissions = new Dictionary<string, PermissionDefinition>();

        foreach (var permission in Groups.Values.SelectMany(group => group.Permissions).Flatten())
        {
            permissions[permission.Name] = permission;
        }

        return permissions.ToFrozenDictionary();
    }

}