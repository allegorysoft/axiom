using System;
using System.Collections.Immutable;
using System.Threading;
using System.Threading.Tasks;
using Allegory.Axiom.Domain.Repositories;

namespace Allegory.Axiom.Permission;

public interface IPermissionGroupDefinitionRecordRepository : IRepository<PermissionGroupDefinitionRecord, Guid>
{
    Task<ImmutableArray<PermissionGroupDefinitionBuilder>> GetDefinitionListAsync(
        CancellationToken cancellationToken = default);
}