using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Allegory.Axiom.DependencyInjection;
using Allegory.Axiom.UnitOfWork;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Options;

namespace Allegory.Axiom.Feature;

public class FeatureSetStore(
    IFeatureSetRecordRepository featureSetRepository,
    IFeatureSetAssignmentRecordRepository assignmentRepository,
    HybridCache hybridCache,
    IUnitOfWorkManager unitOfWorkManager,
    FeatureSetCacheKeyNormalizer cacheKeyNormalizer,
    IOptions<FeatureOptions> options) :
    IFeatureSetStore, ISingletonService
{
    protected IFeatureSetRecordRepository FeatureSetRepository { get; } = featureSetRepository;
    protected IFeatureSetAssignmentRecordRepository AssignmentRepository { get; } = assignmentRepository;
    protected HybridCache HybridCache { get; } = hybridCache;
    protected IUnitOfWorkManager UnitOfWorkManager { get; } = unitOfWorkManager;
    protected FeatureSetCacheKeyNormalizer CacheKeyNormalizer { get; } = cacheKeyNormalizer;
    protected HybridCacheEntryOptions? CacheOptions { get; } = options.Value.FeatureValue.CacheOptions;

    public virtual async Task<IReadOnlyList<FeatureSet>> GetListAsync()
    {
        var entities = await FeatureSetRepository.GetListAsync();
        return entities.Select(set => new FeatureSet(set.Id, set.Name)).ToArray();
    }

    public virtual async Task<FeatureSet?> FindAsync(Guid id)
    {
        var entity = await FeatureSetRepository.FindAsync(e => e.Id == id);
        return entity is null ? null : new FeatureSet(entity.Id, entity.Name);
    }

    public virtual async Task<FeatureSet?> FindAsync(string name)
    {
        var entity = await FeatureSetRepository.FindAsync(e => e.Name == name);
        return entity is null ? null : new FeatureSet(entity.Id, entity.Name);
    }

    public virtual async Task AssignAsync(Guid tenantId, FeatureSetAssignment? assignment)
    {
        var entity = await AssignmentRepository.FindAsync(e => e.TenantId == tenantId);

        if (assignment == null)
        {
            if (entity == null)
            {
                return;
            }

            await AssignmentRepository.RemoveAsync(entity);
        }
        else
        {
            if (entity is null)
            {
                entity = new FeatureSetAssignmentRecord
                {
                    FeatureSetId = assignment.FeatureSetId,
                    TenantId = tenantId,
                    Start = assignment.Start,
                    End = assignment.End
                };

                await AssignmentRepository.AddAsync(entity);
            }
            else
            {
                entity.FeatureSetId = assignment.FeatureSetId;
                entity.Start = assignment.Start;
                entity.End = assignment.End;
            }
        }
    }

    public virtual async ValueTask<FeatureSetAssignment?> FindAssignmentAsync(Guid tenantId)
    {
        var cache = await HybridCache.GetOrCreateAsync(
            CacheKeyNormalizer.NormalizeAssignment(tenantId),
            (instance: this, tenantId),
            static async (state, ct) =>
            {
                await using var uow = state.instance.UnitOfWorkManager.Begin(
                    UnitOfWorkOptions.Suppress, cancellationToken: ct);

                var result = await state.instance.AssignmentRepository.FindAsync(
                    e => e.TenantId == state.tenantId,
                    cancellationToken: CancellationToken.None);

                return result is null
                    ? null
                    : new FeatureSetAssignment(result.FeatureSetId, result.Start, result.End);
            },
            options: CacheOptions);

        return cache;
    }
}