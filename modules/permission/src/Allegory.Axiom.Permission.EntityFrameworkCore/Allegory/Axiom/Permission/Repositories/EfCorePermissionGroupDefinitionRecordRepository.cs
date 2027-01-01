using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Allegory.Axiom.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Allegory.Axiom.Permission;

public class EfCorePermissionGroupDefinitionRecordRepository<TDbContext>(
    IServiceProvider serviceProvider) :
    EfCoreRepository<TDbContext, PermissionGroupDefinitionRecord, Guid>(serviceProvider),
    IPermissionGroupDefinitionRecordRepository
    where TDbContext : DbContext
{
    public virtual async Task<ImmutableArray<PermissionGroupDefinitionBuilder>> GetDefinitionListAsync(
        CancellationToken cancellationToken = default)
    {
        cancellationToken = GetCancellationToken(cancellationToken);

        var queryable = await GetQueryableAsync(false, cancellationToken);
        var groups = await queryable.ToListAsync(cancellationToken);

        var dbContext = await GetDbContextAsync(cancellationToken);
        var permissions = await dbContext
            .Set<PermissionDefinitionRecord>()
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return Build(groups, permissions);
    }

    public static ImmutableArray<PermissionGroupDefinitionBuilder> Build(
        IReadOnlyList<PermissionGroupDefinitionRecord> groupRecords,
        IReadOnlyList<PermissionDefinitionRecord> permissionRecords)
    {
        var groups = ImmutableArray.CreateBuilder<PermissionGroupDefinitionBuilder>(groupRecords.Count);

        foreach (var record in groupRecords)
        {
            var group = new PermissionGroupDefinitionBuilder(
                record.Name,
                record.DisplayName,
                record.Policies.ToHashSet());
            groups.Add(group);

            foreach (var permissionRecord in permissionRecords.Where(p =>
                         p.ParentName is null && p.GroupName == group.Name))
            {
                var permission = group.AddPermission(
                    permissionRecord.Name,
                    permissionRecord.DisplayName,
                    permissionRecord.TenancySide,
                    permissionRecord.Policies.ToHashSet(),
                    permissionRecord.IsEnabled);

                AddChildren(permission, permissionRecords);
            }
        }

        return groups.ToImmutable();

        static void AddChildren(
            PermissionDefinitionBuilder parent,
            IReadOnlyList<PermissionDefinitionRecord> permissionRecords)
        {
            foreach (var record in permissionRecords.Where(p => p.ParentName == parent.Name))
            {
                var child = parent.AddChild(
                    record.Name,
                    record.DisplayName,
                    record.TenancySide,
                    record.Policies.ToHashSet(),
                    record.IsEnabled);

                AddChildren(child, permissionRecords);
            }
        }
    }
}