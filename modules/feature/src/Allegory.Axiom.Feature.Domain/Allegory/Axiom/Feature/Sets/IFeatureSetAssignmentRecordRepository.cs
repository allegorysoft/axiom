using System;
using System.Threading;
using System.Threading.Tasks;
using Allegory.Axiom.Domain.Repositories;

namespace Allegory.Axiom.Feature;

public interface IFeatureSetAssignmentRecordRepository : IRepository<FeatureSetAssignmentRecord, Guid>
{
    Task MoveAssigneesAsync(
        Guid sourceFeatureSetId,
        Guid targetFeatureSetId,
        CancellationToken cancellationToken = default);
}
