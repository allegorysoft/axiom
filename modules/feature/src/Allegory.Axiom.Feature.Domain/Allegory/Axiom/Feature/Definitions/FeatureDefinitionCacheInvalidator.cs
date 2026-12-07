using System.Threading.Tasks;
using Allegory.Axiom.Domain.Entities.Events;
using Allegory.Axiom.EventBus.Local;
using Allegory.Axiom.Priority;
using Allegory.Axiom.UnitOfWork;
using Microsoft.Extensions.Caching.Hybrid;

namespace Allegory.Axiom.Feature;

public class FeatureDefinitionCacheInvalidator(
    HybridCache cache,
    FeatureDefinitionCacheKeyNormalizer cacheKeyNormalizer,
    IUnitOfWorkManager unitOfWorkManager) :
    ILocalEventHandler<EntityChanged<FeatureDefinitionRecord>>
{
    protected HybridCache Cache { get; } = cache;
    protected IUnitOfWorkManager UnitOfWorkManager { get; } = unitOfWorkManager;
    protected FeatureDefinitionCacheKeyNormalizer CacheKeyNormalizer { get; } = cacheKeyNormalizer;

    public Task HandleAsync(EntityChanged<FeatureDefinitionRecord> payload)
    {
        var uow = UnitOfWorkManager.RequiredCurrent;

        uow.AddHook(
            UnitOfWorkHookPoint.AfterComplete,
            async () => { await Cache.RemoveAsync(CacheKeyNormalizer.Key); },
            PriorityLevel.Highest);

        return Task.CompletedTask;
    }
}