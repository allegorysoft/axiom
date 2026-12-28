using System;
using System.Collections.Frozen;
using System.Collections.Immutable;
using System.Threading;
using System.Threading.Tasks;
using Allegory.Axiom.UnitOfWork;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;

namespace Allegory.Axiom.Feature;

public class FeatureDefinitionStore(
    ILogger<FeatureDefinitionStore> logger,
    FeatureDefinitionCacheKeyNormalizer cacheKeyNormalizer,
    HybridCache hybridCache,
    IFeatureDefinitionRecordRepository repository,
    IUnitOfWorkManager unitOfWorkManager) :
    IFeatureDefinitionStore
{
    protected ILogger<FeatureDefinitionStore> Logger { get; } = logger;
    protected HybridCache HybridCache { get; } = hybridCache;
    protected IFeatureDefinitionRecordRepository Repository { get; } = repository;
    protected IUnitOfWorkManager UnitOfWorkManager { get; } = unitOfWorkManager;
    protected FeatureDefinitionCacheKeyNormalizer CacheKeyNormalizer { get; } = cacheKeyNormalizer;
    protected HybridCacheEntryOptions ReadCacheOptions { get; } = new() {Expiration = TimeSpan.FromDays(1)};

    public virtual async ValueTask<ImmutableArray<FeatureDefinition>> GetListAsync()
    {
        var definitions = await GetDefinitionListAsync();
        return definitions.Values;
    }

    public virtual async ValueTask<FeatureDefinition?> FindAsync(string name)
    {
        var definitions = await GetDefinitionListAsync();
        definitions.TryGetValue(name, out var feature);

        return feature;
    }

    protected virtual async ValueTask<FrozenDictionary<string, FeatureDefinition>> GetDefinitionListAsync()
    {
        var cache = await HybridCache.GetOrCreateAsync(
            CacheKeyNormalizer.Key,
            this,
            static async (instance, ct) =>
            {
                using var activity = FeatureActivity.Source.StartActivity("Feature.Definitions.LoadFromDb");

                await using var uow = instance.UnitOfWorkManager.Begin(
                    cancellationToken: ct,
                    options: UnitOfWorkOptions.Suppress);

                var features = await instance.Repository.GetDefinitionListAsync(
                    cancellationToken: CancellationToken.None);

                instance.Logger.LogFeaturesLoadedFromDatabase();

                return new FeatureDefinitionCacheItem
                {
                    Definitions = features.ToFrozenDictionary(kvp => kvp.Name, kvp => kvp)
                };
            },
            ReadCacheOptions);

        return cache.Definitions;
    }
}