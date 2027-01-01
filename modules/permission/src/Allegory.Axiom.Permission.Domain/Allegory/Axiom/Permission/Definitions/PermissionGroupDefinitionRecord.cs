using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using Allegory.Axiom.Domain.Entities;

namespace Allegory.Axiom.Permission;

public class PermissionGroupDefinitionRecord : AggregateRoot<Guid>
{
    public const int MaxNameLength = 128;
    public const int MaxDisplayNameKeyLength = 20;
    public const int MaxDisplayNameValueLength = 256;

    protected PermissionGroupDefinitionRecord() { }

    public PermissionGroupDefinitionRecord(
        string name,
        KeyValuePair<string, string>? displayName = null,
        ImmutableSortedSet<string>? policies = null)
    {
        SetName(name);
        SetDisplayName(displayName);

        Policies = policies ?? ImmutableSortedSet<string>.Empty;
    }

    public string Name { get; protected set; } = null!;
    public KeyValuePair<string, string>? DisplayName { get; protected set; }
    public ImmutableSortedSet<string> Policies { get; set; } = null!;

    public void SetName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(name.Length, MaxNameLength);

        Name = name;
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