using System;
using System.Collections.Immutable;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Allegory.Axiom.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Allegory.Axiom.Feature;

public class EfCoreFeatureDefinitionRecordRepository<TDbContext>(
    IServiceProvider serviceProvider) :
    EfCoreRepository<TDbContext, FeatureDefinitionRecord, Guid>(serviceProvider),
    IFeatureDefinitionRecordRepository
    where TDbContext : DbContext
{
    public virtual async Task<ImmutableArray<FeatureDefinition>> GetDefinitionListAsync(
        CancellationToken cancellationToken = default)
    {
        cancellationToken = GetCancellationToken(cancellationToken);
        var queryable = await GetQueryableAsync(false, cancellationToken);

        var records = await queryable
            .Select(x => new
            {
                x.Name,
                x.DefaultValue,
                x.IsPublic,
            })
            .ToListAsync(cancellationToken);

        return records
            .Select(x => new FeatureDefinition(
                x.Name,
                x.DefaultValue == null ? null : new FeatureValue(JsonElement.Parse(x.DefaultValue)),
                x.IsPublic))
            .ToImmutableArray();
    }
}