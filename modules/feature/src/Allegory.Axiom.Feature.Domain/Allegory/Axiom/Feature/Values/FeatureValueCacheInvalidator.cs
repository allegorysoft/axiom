using System.Threading.Tasks;
using Allegory.Axiom.Domain.Entities.Events;
using Allegory.Axiom.EventBus.Local;
using Allegory.Axiom.Priority;
using Allegory.Axiom.UnitOfWork;
using Microsoft.Extensions.Caching.Hybrid;

namespace Allegory.Axiom.Feature;

public class FeatureValueCacheInvalidator(
    FeatureValueCacheKeyNormalizer keyNormalizer,
    HybridCache cache,
    IUnitOfWorkManager unitOfWorkManager) :
    ILocalEventHandler<EntityChanged<FeatureValueRecord>>
{
    protected HybridCache Cache { get; } = cache;
    protected FeatureValueCacheKeyNormalizer KeyNormalizer { get; } = keyNormalizer;
    protected IUnitOfWorkManager UnitOfWorkManager { get; } = unitOfWorkManager;

    public Task HandleAsync(EntityChanged<FeatureValueRecord> payload)
    {
        var uow = UnitOfWorkManager.RequiredCurrent;
        var entity = payload.Entity;

        var key = KeyNormalizer.Normalize(entity.Name, entity.Identifier);

        uow.AddHook(
            UnitOfWorkHookPoint.AfterComplete,
            async () => { await Cache.RemoveAsync(key); },
            PriorityLevel.Highest);

        return Task.CompletedTask;
    }
}