using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using Allegory.Axiom.Domain.Entities;
using Allegory.Axiom.MultiTenancy;

namespace Allegory.Axiom.Permission;

public class PermissionDefinitionRecord : AggregateRoot<Guid>
{
    public const int MaxNameLength = 128;
    public const int MaxGroupNameLength = 128;
    public const int MaxParentNameLength = 128;
    public const int MaxDisplayNameKeyLength = 20;
    public const int MaxDisplayNameValueLength = 256;

    protected PermissionDefinitionRecord() { }

    public PermissionDefinitionRecord(
        string name,
        string groupName,
        string? parentName = null,
        KeyValuePair<string, string>? displayName = null,
        TenancySide tenancySide = TenancySide.Hybrid,
        ImmutableSortedSet<string>? policies = null,
        bool isEnabled = true)
    {
        SetName(name);
        SetGroupName(groupName);
        SetParentName(parentName);
        SetDisplayName(displayName);

        TenancySide = tenancySide;
        Policies = policies ?? ImmutableSortedSet<string>.Empty;
        IsEnabled = isEnabled;
    }

    public string Name { get; protected set; } = null!;
    public string GroupName { get; protected set; } = null!;
    public string? ParentName { get; protected set; }
    public KeyValuePair<string, string>? DisplayName { get; protected set; }
    public TenancySide TenancySide { get; set; }
    public ImmutableSortedSet<string> Policies { get; set; } = null!;
    public bool IsEnabled { get; set; }

    public void SetName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(name.Length, MaxNameLength);

        Name = name;
    }

    public void SetGroupName(string groupName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(groupName);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(groupName.Length, MaxGroupNameLength);

        GroupName = groupName;
    }

    public void SetParentName(string? parentName)
    {
        if (parentName == null)
        {
            ParentName = null;
            return;
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(parentName);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(parentName.Length, MaxParentNameLength);

        ParentName = parentName;
    }

    public void SetDisplayName(KeyValuePair<string, string>? displayName)
    {
        if (displayName == null)
        {
            DisplayName = null;
            return;
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(displayName.Value.Key);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(
            displayName.Value.Key.Length, MaxDisplayNameKeyLength);
        ArgumentException.ThrowIfNullOrWhiteSpace(displayName.Value.Value);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(
            displayName.Value.Value.Length, MaxDisplayNameValueLength);

        DisplayName = displayName;
    }
}