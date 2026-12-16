using System.Threading.Tasks;
using Allegory.Axiom.Domain.Entities.Events;
using Allegory.Axiom.EventBus.Local;
using Allegory.Axiom.Priority;
using Allegory.Axiom.UnitOfWork;
using Microsoft.Extensions.Caching.Hybrid;

namespace Allegory.Axiom.Feature;

public class FeatureSetAssignmentCacheInvalidator(
    FeatureSetCacheKeyNormalizer keyNormalizer,
    HybridCache cache,
    IUnitOfWorkManager unitOfWorkManager) :
    ILocalEventHandler<EntityChanged<FeatureSetAssignmentRecord>>
{
    protected HybridCache Cache { get; } = cache;
    protected IUnitOfWorkManager UnitOfWorkManager { get; } = unitOfWorkManager;
    protected FeatureSetCacheKeyNormalizer KeyNormalizer { get; } = keyNormalizer;

    public Task HandleAsync(EntityChanged<FeatureSetAssignmentRecord> payload)
    {
        var uow = UnitOfWorkManager.RequiredCurrent;
        var entity = payload.Entity;

        var key = KeyNormalizer.NormalizeAssignment(entity.TenantId);

        uow.AddHook(
            UnitOfWorkHookPoint.AfterComplete,
            async () => { await Cache.RemoveAsync(key); },
            PriorityLevel.Highest);

        return Task.CompletedTask;
    }
}
