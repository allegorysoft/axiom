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

namespace Allegory.Axiom.Permission;

public class PermissionDefinitionSynchronizer(
    ILogger<PermissionDefinitionSynchronizer> logger,
    IPermissionDefinitionProvider permissionDefinitionProvider,
    IDistributedLock distributedLock,
    ICacheKeyNormalizer cacheKeyNormalizer,
    HybridCache hybridCache,
    IUnitOfWorkManager unitOfWorkManager,
    IPermissionGroupDefinitionRecordRepository groupRepository,
    IPermissionDefinitionRecordRepository permissionRepository) :
    ISingletonService
{
    protected ILogger<PermissionDefinitionSynchronizer> Logger { get; } = logger;
    protected IPermissionDefinitionProvider PermissionDefinitionProvider { get; } = permissionDefinitionProvider;
    protected IDistributedLock DistributedLock { get; } = distributedLock;
    protected ICacheKeyNormalizer CacheKeyNormalizer { get; } = cacheKeyNormalizer;
    protected HybridCache HybridCache { get; } = hybridCache;
    protected IUnitOfWorkManager UnitOfWorkManager { get; } = unitOfWorkManager;
    protected IPermissionGroupDefinitionRecordRepository GroupRepository { get; } = groupRepository;
    protected IPermissionDefinitionRecordRepository PermissionRepository { get; } = permissionRepository;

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
        using var activity = PermissionActivity.Source.StartActivity("Permission.Definitions.Synchronize");

        try
        {
            foreach (var (_, group) in PermissionDefinitionProvider.Groups)
            {
                await SynchronizeAsync(group, cancellationToken);
            }

            foreach (var (_, permission) in PermissionDefinitionProvider.Permissions)
            {
                await SynchronizeAsync(permission, cancellationToken);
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
        PermissionGroupDefinition definition,
        CancellationToken cancellationToken = default)
    {
        await using var handle = await DistributedLock.TryAcquireAsync(
            $"permissions:groups:syncing:{definition.Name}",
            cancellationToken: cancellationToken);

        if (handle is null)
        {
            Logger.LogGroupSynchronizationSkipped(definition.Name);
            return;
        }

        var cacheKey = CacheKeyNormalizer.Normalize($"permissions:groups:sync:{definition.Name}");
        var cachedHash = await HybridCache.GetOrCreateAsync(
            cacheKey,
            static _ => ValueTask.FromResult<ulong>(0),
            HashReadCacheOptions,
            cancellationToken: cancellationToken);

        var hash = ComputeHash(definition);

        if (hash == cachedHash)
        {
            Logger.LogGroupSynchronizationSkippedNoChanges(definition.Name);
            return;
        }

        await using var uow = UnitOfWorkManager.Begin(cancellationToken: cancellationToken);

        var record = await GroupRepository.FindAsync(
            x => x.Name == definition.Name,
            cancellationToken: CancellationToken.None);

        if (record is null)
        {
            await GroupRepository.AddAsync(
                new PermissionGroupDefinitionRecord(
                    definition.Name,
                    definition.DisplayName,
                    definition.Policies),
                cancellationToken: CancellationToken.None);
        }
        else
        {
            record.SetDisplayName(definition.DisplayName);
            record.Policies = definition.Policies;
        }

        uow.AddHook(UnitOfWorkHookPoint.AfterComplete, async () =>
        {
            await HybridCache.SetAsync(
                cacheKey,
                hash,
                HashWriteCacheOptions,
                cancellationToken: CancellationToken.None);
            Logger.LogGroupSynchronized(definition.Name);
        });

        await uow.TryCompleteAsync(CancellationToken.None);
    }

    protected virtual async Task SynchronizeAsync(
        PermissionDefinition definition,
        CancellationToken cancellationToken = default)
    {
        await using var handle = await DistributedLock.TryAcquireAsync(
            $"permissions:syncing:{definition.Name}",
            cancellationToken: cancellationToken);

        if (handle is null)
        {
            Logger.LogPermissionSynchronizationSkipped(definition.Name);
            return;
        }

        var cacheKey = CacheKeyNormalizer.Normalize($"permissions:sync:{definition.Name}");
        var cachedHash = await HybridCache.GetOrCreateAsync(
            cacheKey,
            static _ => ValueTask.FromResult<ulong>(0), // Never called because DisableUnderlyingData flag
            HashReadCacheOptions,
            cancellationToken: cancellationToken);

        var hash = ComputeHash(definition);

        if (hash == cachedHash)
        {
            Logger.LogPermissionSynchronizationSkippedNoChanges(definition.Name);
            return;
        }

        await using var uow = UnitOfWorkManager.Begin(cancellationToken: cancellationToken);

        var record = await PermissionRepository.FindAsync(
            x => x.Name == definition.Name,
            cancellationToken: CancellationToken.None);

        if (record is null)
        {
            await PermissionRepository.AddAsync(
                new PermissionDefinitionRecord(
                    definition.Name,
                    definition.Group.Name,
                    definition.Parent?.Name,
                    definition.DisplayName,
                    definition.TenancySide,
                    definition.Policies,
                    definition.IsEnabled),
                cancellationToken: CancellationToken.None);
        }
        else
        {
            record.SetGroupName(definition.Group.Name);
            record.SetParentName(definition.Parent?.Name);
            record.SetDisplayName(definition.DisplayName);
            record.TenancySide = definition.TenancySide;
            record.Policies = definition.Policies;
            record.IsEnabled = definition.IsEnabled;
        }

        uow.AddHook(UnitOfWorkHookPoint.AfterComplete, async () =>
        {
            await HybridCache.SetAsync(
                cacheKey,
                hash,
                HashWriteCacheOptions,
                cancellationToken: CancellationToken.None);
            Logger.LogPermissionSynchronized(definition.Name);
        });

        await uow.TryCompleteAsync(CancellationToken.None);
    }

    protected virtual ulong ComputeHash(PermissionGroupDefinition definition)
    {
        var json = JsonSerializer.Serialize(new
        {
            definition.Name,
            definition.DisplayName,
            definition.Policies
        });

        return XxHash64.HashToUInt64(Encoding.UTF8.GetBytes(json));
    }

    protected virtual ulong ComputeHash(PermissionDefinition definition)
    {
        var json = JsonSerializer.Serialize(new
        {
            definition.Name,
            GroupName = definition.Group.Name,
            ParentName = definition.Parent?.Name,
            definition.DisplayName,
            definition.TenancySide,
            definition.Policies,
            definition.IsEnabled
        });

        return XxHash64.HashToUInt64(Encoding.UTF8.GetBytes(json));
    }
}