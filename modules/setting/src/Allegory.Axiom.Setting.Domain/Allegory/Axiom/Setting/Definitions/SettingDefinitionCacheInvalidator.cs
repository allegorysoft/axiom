using System.Threading.Tasks;
using Allegory.Axiom.Domain.Entities.Events;
using Allegory.Axiom.EventBus.Local;
using Allegory.Axiom.Priority;
using Allegory.Axiom.UnitOfWork;
using Microsoft.Extensions.Caching.Hybrid;

namespace Allegory.Axiom.Setting;

public class SettingDefinitionCacheInvalidator(
    HybridCache cache,
    SettingDefinitionCacheKeyNormalizer cacheKeyNormalizer,
    IUnitOfWorkManager unitOfWorkManager) :
    ILocalEventHandler<EntityChanged<SettingDefinitionRecord>>
{
    protected HybridCache Cache { get; } = cache;
    protected IUnitOfWorkManager UnitOfWorkManager { get; } = unitOfWorkManager;
    protected SettingDefinitionCacheKeyNormalizer CacheKeyNormalizer { get; } = cacheKeyNormalizer;

    public Task HandleAsync(EntityChanged<SettingDefinitionRecord> payload)
    {
        var uow = UnitOfWorkManager.RequiredCurrent;

        uow.AddHook(
            UnitOfWorkHookPoint.AfterComplete,
            async () => { await Cache.RemoveAsync(CacheKeyNormalizer.Key); },
            PriorityLevel.Highest);

        return Task.CompletedTask;
    }
}