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
    IFeatureSetRecordRepository repository,
    FeatureSetManager manager,
    IFeatureSetAssignmentRecordRepository assignmentRepository,
    HybridCache hybridCache,
    IUnitOfWorkManager unitOfWorkManager,
    FeatureSetCacheKeyNormalizer cacheKeyNormalizer,
    IOptions<FeatureOptions> options) :
    IFeatureSetStore, ISingletonService
{
    protected IFeatureSetRecordRepository Repository { get; } = repository;
    protected IFeatureSetAssignmentRecordRepository AssignmentRepository { get; } = assignmentRepository;
    protected FeatureSetManager Manager { get; } = manager;
    protected HybridCache HybridCache { get; } = hybridCache;
    protected IUnitOfWorkManager UnitOfWorkManager { get; } = unitOfWorkManager;
    protected FeatureSetCacheKeyNormalizer CacheKeyNormalizer { get; } = cacheKeyNormalizer;
    protected HybridCacheEntryOptions? CacheOptions { get; } = options.Value.FeatureValue.CacheOptions;

    public virtual async Task<IReadOnlyList<FeatureSet>> GetListAsync()
    {
        return await Repository.GetFeatureSetListAsync();
    }

    public virtual async Task<FeatureSet?> FindAsync(Guid id)
    {
        return await Repository.FindFeatureSetAsync(e => e.Id == id);
    }

    public virtual async Task<FeatureSet?> FindAsync(string name)
    {
        return await Repository.FindFeatureSetAsync(e => e.Name == name);
    }

    public virtual async Task AssignAsync(Guid tenantId, FeatureSetAssignment? assignment)
    {
        await Manager.AssignAsync(tenantId, assignment);
    }

    public virtual async ValueTask<FeatureSetAssignment?> FindAssignmentAsync(Guid tenantId)
    {
        var cache = await HybridCache.GetOrCreateAsync(
            CacheKeyNormalizer.NormalizeAssignment(tenantId),
            (instance: this, tenantId),
            static async (state, ct) =>
            {
                using var activity = FeatureActivity.Source.StartActivity("Feature.Sets.FindAssignment.LoadFromDb");
                activity?.AddTag("tenant.id", state.tenantId);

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