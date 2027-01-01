using System.Collections.Generic;
using System.Collections.Immutable;
using System.Text.Json;
using Allegory.Axiom.EntityFrameworkCore;
using Allegory.Axiom.MultiTenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Allegory.Axiom.Permission;

public abstract class PermissionModelBuilderContributorBase : IModelBuilderContributor
{
    public void Contribute(ModelBuilder builder, DbContext context)
    {
        if (!builder.TenancySide.HasFlag(TenancySide.Host))
        {
            return;
        }

        if (PermissionDefaults.IsSynchronizationEnabled)
        {
            builder.Entity<PermissionGroupDefinitionRecord>(e =>
            {
                e.Property(p => p.Name)
                    .HasMaxLength(PermissionGroupDefinitionRecord.MaxNameLength)
                    .IsRequired();

                e.Property(p => p.DisplayName)
                    .HasMaxLength(1024)
                    .HasConversion(
                        static v => v == null ? null : JsonSerializer.Serialize(v.Value),
                        static v => string.IsNullOrWhiteSpace(v)
                            ? null
                            : JsonSerializer.Deserialize<KeyValuePair<string, string>>(v),
                        ValueComparer.CreateDefault<KeyValuePair<string, string>?>(favorStructuralComparisons: false));

                e.Property(p => p.Policies)
                    .HasConversion(
                        static v => v.Count > 0 ? JsonSerializer.Serialize(v) : string.Empty,
                        static v => string.IsNullOrWhiteSpace(v)
                            ? ImmutableSortedSet<string>.Empty
                            : JsonSerializer.Deserialize<ImmutableSortedSet<string>>(v) ??
                              ImmutableSortedSet<string>.Empty,
                        ValueComparer.CreateDefault<ImmutableSortedSet<string>>(favorStructuralComparisons: false));

                if (builder.ShouldCreateIndexes)
                {
                    e.HasIndex(p => p.Name).IsUnique();
                }
            });

            builder.Entity<PermissionDefinitionRecord>(e =>
            {
                e.Property(p => p.Name)
                    .HasMaxLength(PermissionDefinitionRecord.MaxNameLength)
                    .IsRequired();

                e.Property(p => p.GroupName)
                    .HasMaxLength(PermissionDefinitionRecord.MaxGroupNameLength)
                    .IsRequired();

                e.Property(p => p.ParentName)
                    .HasMaxLength(PermissionDefinitionRecord.MaxParentNameLength);

                e.Property(p => p.DisplayName)
                    .HasMaxLength(1024)
                    .HasConversion(
                        static v => v == null ? null : JsonSerializer.Serialize(v.Value),
                        static v => string.IsNullOrWhiteSpace(v)
                            ? null
                            : JsonSerializer.Deserialize<KeyValuePair<string, string>>(v),
                        ValueComparer.CreateDefault<KeyValuePair<string, string>?>(favorStructuralComparisons: false));

                e.Property(p => p.Policies)
                    .HasConversion(
                        static v => v.Count > 0 ? JsonSerializer.Serialize(v) : string.Empty,
                        static v => string.IsNullOrWhiteSpace(v)
                            ? ImmutableSortedSet<string>.Empty
                            : JsonSerializer.Deserialize<ImmutableSortedSet<string>>(v) ??
                              ImmutableSortedSet<string>.Empty,
                        ValueComparer.CreateDefault<ImmutableSortedSet<string>>(favorStructuralComparisons: false));

                if (builder.ShouldCreateIndexes)
                {
                    e.HasIndex(p => p.Name).IsUnique();
                    e.HasIndex(p => p.GroupName);
                    e.HasIndex(p => p.ParentName);
                }
            });
        }
        else
        {
            builder.Ignore<PermissionGroupDefinitionRecord>();
            builder.Ignore<PermissionDefinitionRecord>();
        }

        ContributeCore(builder, context);
    }

    protected abstract void ContributeCore(ModelBuilder builder, DbContext context);
}