using System;
using System.Collections.Immutable;
using System.Threading;
using System.Threading.Tasks;
using Allegory.Axiom.Domain.Repositories;

namespace Allegory.Axiom.Feature;

public interface IFeatureDefinitionRecordRepository : IRepository<FeatureDefinitionRecord, Guid>
{
    Task<ImmutableArray<FeatureDefinition>> GetDefinitionListAsync(
        CancellationToken cancellationToken = default);
}