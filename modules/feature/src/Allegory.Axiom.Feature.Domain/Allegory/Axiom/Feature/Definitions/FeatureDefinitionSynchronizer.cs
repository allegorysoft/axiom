using System;
using System.Diagnostics;
using System.IO.Hashing;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Allegory.Axiom.Caching;
using Allegory.Axiom.DependencyInjection;
using Allegory.Axiom.DistributedLocking;
using Allegory.Axiom.UnitOfWork;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;

namespace Allegory.Axiom.Feature;

public class FeatureDefinitionSynchronizer(
    ILogger<FeatureDefinitionSynchronizer> logger,
    IFeatureDefinitionProvider featureDefinitionProvider,
    IDistributedLock distributedLock,
    ICacheKeyNormalizer cacheKeyNormalizer,
    HybridCache hybridCache,
    IUnitOfWorkManager unitOfWorkManager,
    IFeatureDefinitionRecordRepository repository) :
    ISingletonService
{
    protected ILogger<FeatureDefinitionSynchronizer> Logger { get; } = logger;
    protected IFeatureDefinitionProvider FeatureDefinitionProvider { get; } = featureDefinitionProvider;
    protected IDistributedLock DistributedLock { get; } = distributedLock;
    protected ICacheKeyNormalizer CacheKeyNormalizer { get; } = cacheKeyNormalizer;
    protected HybridCache HybridCache { get; } = hybridCache;
    protected IUnitOfWorkManager UnitOfWorkManager { get; } = unitOfWorkManager;
    protected IFeatureDefinitionRecordRepository Repository { get; } = repository;

    protected HybridCacheEntryOptions HashReadCacheOptions { get; } = new()
    {
        Flags = HybridCacheEntryFlags.DisableUnderlyingData
    };

    protected HybridCacheEntryOptions HashWriteCacheOptions { get; } = new()
    {
        Expiration = TimeSpan.FromDays(30),
        Flags = HybridCacheEntryFlags.DisableLocalCache
    };

    public virtual async Task SynchronizeAsync(CancellationToken cancellationToken = default)
    {
        using var activity = FeatureActivity.Source.StartActivity("Feature.Synchronize.Definitions");

        try
        {
            foreach (var (_, definition) in FeatureDefinitionProvider.Definitions)
            {
                await SynchronizeAsync(definition, cancellationToken);
            }
        }
        catch (Exception e)
        {
            if (activity != null)
            {
                activity.AddException(e);
                activity.SetStatus(ActivityStatusCode.Error, e.Message);
            }

            throw;
        }
    }

    protected virtual async Task SynchronizeAsync(
        FeatureDefinition definition,
        CancellationToken cancellationToken = default)
    {
        await using var handle = await DistributedLock.TryAcquireAsync(
            $"features:syncing:{definition.Name}",
            cancellationToken: cancellationToken);

        if (handle is null)
        {
            Logger.LogSynchronizationSkipped(definition.Name);
            return;
        }

        var cacheKey = CacheKeyNormalizer.Normalize($"features:sync:{definition.Name}");
        var cachedHash = await HybridCache.GetOrCreateAsync(
            cacheKey,
            static _ => ValueTask.FromResult<ulong>(0), // Never called because DisableUnderlyingData flag
            HashReadCacheOptions,
            cancellationToken: cancellationToken);

        var json = JsonSerializer.Serialize(definition);
        var hash = XxHash64.HashToUInt64(Encoding.UTF8.GetBytes(json));

        if (hash == cachedHash)
        {
            Logger.LogSynchronizationSkippedNoChanges(definition.Name);
            return;
        }

        await using var uow = UnitOfWorkManager.Begin(cancellationToken: cancellationToken);

        var record = await Repository.FindAsync(
            x => x.Name == definition.Name,
            cancellationToken: CancellationToken.None);

        if (record is null)
        {
            await Repository.AddAsync(
                new FeatureDefinitionRecord(
                    definition.Name,
                    definition.DefaultValue,
                    definition.IsPublic),
                cancellationToken: CancellationToken.None);
        }
        else
        {
            record.SetDefaultValue(definition.DefaultValue);
            record.IsPublic = definition.IsPublic;
        }

        uow.AddHook(UnitOfWorkHookPoint.AfterComplete, async () =>
        {
            await HybridCache.SetAsync(
                cacheKey,
                hash,
                HashWriteCacheOptions,
                cancellationToken: CancellationToken.None);
            Logger.LogSynchronized(definition.Name);
        });

        await uow.TryCompleteAsync(CancellationToken.None);
    }
}