using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Allegory.Axiom.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Allegory.Axiom.Feature;

public class EfCoreFeatureSetRecordRepository<TDbContext>(
    IServiceProvider serviceProvider) :
    EfCoreRepository<TDbContext, FeatureSetRecord, Guid>(serviceProvider),
    IFeatureSetRecordRepository
    where TDbContext : DbContext
{
    public virtual async Task<FeatureSet?> FindFeatureSetAsync(
        Expression<Func<FeatureSet, bool>> predicate,
        CancellationToken cancellationToken = default)
    {
        cancellationToken = GetCancellationToken(cancellationToken);
        var queryable = await GetQueryableAsync(false, cancellationToken);

        return await queryable
            .Select(x => new FeatureSet { Id = x.Id, Name = x.Name })
            .FirstOrDefaultAsync(predicate, cancellationToken);
    }

    public virtual async Task<IReadOnlyList<FeatureSet>> GetFeatureSetListAsync(
        CancellationToken cancellationToken = default)
    {
        cancellationToken = GetCancellationToken(cancellationToken);
        var queryable = await GetQueryableAsync(false, cancellationToken);

        return await queryable
            .Select(x => new FeatureSet { Id = x.Id, Name = x.Name })
            .ToListAsync(cancellationToken);
    }
}