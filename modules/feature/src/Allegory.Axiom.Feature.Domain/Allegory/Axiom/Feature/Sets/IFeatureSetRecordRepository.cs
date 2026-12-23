using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Allegory.Axiom.Domain.Repositories;

namespace Allegory.Axiom.Feature;

public interface IFeatureSetRecordRepository : IRepository<FeatureSetRecord, Guid>
{
    Task<FeatureSet?> FindFeatureSetAsync(
        Expression<Func<FeatureSet, bool>> predicate,
        CancellationToken  cancellationToken = default);

    Task<IReadOnlyList<FeatureSet>> GetFeatureSetListAsync(
        CancellationToken cancellationToken = default);
}