using System.Threading.Tasks;
using Allegory.Axiom.Domain.Entities.Events;
using Allegory.Axiom.EventBus.Local;
using Allegory.Axiom.Priority;
using Allegory.Axiom.UnitOfWork;
using Microsoft.Extensions.Caching.Hybrid;

namespace Allegory.Axiom.Localization;

public class LocalizationCacheInvalidator(
    HybridCache cache,
    LocalizationCacheKeyNormalizer cacheKeyNormalizer,
    IUnitOfWorkManager unitOfWorkManager) :
    ILocalEventHandler<EntityChanged<LocalizationRecord>>
{
    protected HybridCache Cache { get; } = cache;
    protected LocalizationCacheKeyNormalizer CacheKeyNormalizer { get; } = cacheKeyNormalizer;
    protected IUnitOfWorkManager UnitOfWorkManager { get; } = unitOfWorkManager;

    public Task HandleAsync(EntityChanged<LocalizationRecord> payload)
    {
        var uow = UnitOfWorkManager.RequiredCurrent;

        if (payload.ChangeType is EntityChangeType.Created or EntityChangeType.Deleted)
        {
            uow.AddHook(
                UnitOfWorkHookPoint.AfterComplete,
                async () => { await Cache.RemoveAsync(CacheKeyNormalizer.ResourcesKey); },
                PriorityLevel.Highest);
        }

        var key = CacheKeyNormalizer.Normalize(payload.Entity.Name, payload.Entity.Culture);

        uow.AddHook(
            UnitOfWorkHookPoint.AfterComplete,
            async () => { await Cache.RemoveAsync(key); },
            PriorityLevel.Highest);

        return Task.CompletedTask;
    }
}