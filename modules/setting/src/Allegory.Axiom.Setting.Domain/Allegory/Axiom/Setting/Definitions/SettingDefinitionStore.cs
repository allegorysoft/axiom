using System;
using System.Collections.Frozen;
using System.Collections.Immutable;
using System.Threading;
using System.Threading.Tasks;
using Allegory.Axiom.UnitOfWork;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;

namespace Allegory.Axiom.Setting;

public class SettingDefinitionStore(
    ILogger<SettingDefinitionStore> logger,
    SettingDefinitionCacheKeyNormalizer cacheKeyNormalizer,
    HybridCache hybridCache,
    ISettingDefinitionRecordRepository repository,
    IUnitOfWorkManager unitOfWorkManager) :
    ISettingDefinitionStore
{
    protected ILogger<SettingDefinitionStore> Logger { get; } = logger;
    protected HybridCache HybridCache { get; } = hybridCache;
    protected ISettingDefinitionRecordRepository Repository { get; } = repository;
    protected IUnitOfWorkManager UnitOfWorkManager { get; } = unitOfWorkManager;
    protected SettingDefinitionCacheKeyNormalizer CacheKeyNormalizer { get; } = cacheKeyNormalizer;
    protected HybridCacheEntryOptions ReadCacheOptions { get; } = new() {Expiration = TimeSpan.FromDays(1)};

    public virtual async ValueTask<ImmutableArray<SettingDefinition>> GetListAsync()
    {
        var definitions = await GetDefinitionListAsync();
        return definitions.Values;
    }

    public virtual async ValueTask<SettingDefinition?> FindAsync(string name)
    {
        var definitions = await GetDefinitionListAsync();
        definitions.TryGetValue(name, out var setting);

        return setting;
    }

    protected virtual async ValueTask<FrozenDictionary<string, SettingDefinition>> GetDefinitionListAsync()
    {
        var cache = await HybridCache.GetOrCreateAsync(
            CacheKeyNormalizer.Key,
            this,
            static async (instance, ct) =>
            {
                using var activity = SettingActivity.Source.StartActivity("Setting.Definitions.LoadFromDb");

                await using var uow = instance.UnitOfWorkManager.Begin(
                    cancellationToken: ct,
                    options: UnitOfWorkOptions.Suppress);

                var settings = await instance.Repository.GetDefinitionListAsync(
                    cancellationToken: CancellationToken.None);

                instance.Logger.LogSettingsLoadedFromDatabase();

                return new SettingDefinitionCacheItem
                {
                    Definitions = settings.ToFrozenDictionary(kvp => kvp.Name, kvp => kvp)
                };
            },
            ReadCacheOptions);

        return cache.Definitions;
    }
}