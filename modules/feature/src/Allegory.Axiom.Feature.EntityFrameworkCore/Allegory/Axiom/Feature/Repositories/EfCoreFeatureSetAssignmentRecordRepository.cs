using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Allegory.Axiom.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Allegory.Axiom.Feature;

public class EfCoreFeatureSetAssignmentRecordRepository<TDbContext>(
    IServiceProvider serviceProvider) :
    EfCoreRepository<TDbContext, FeatureSetAssignmentRecord, Guid>(serviceProvider),
    IFeatureSetAssignmentRecordRepository
    where TDbContext : DbContext
{
    public virtual async Task MoveAssigneesAsync(
        Guid sourceFeatureSetId,
        Guid targetFeatureSetId,
        CancellationToken cancellationToken = default)
    {
        cancellationToken = GetCancellationToken(cancellationToken);
        var set = await GetDbSetAsync(cancellationToken);

        await set
            .Where(e => e.FeatureSetId == sourceFeatureSetId)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(e => e.FeatureSetId, targetFeatureSetId),
                cancellationToken);
    }
}