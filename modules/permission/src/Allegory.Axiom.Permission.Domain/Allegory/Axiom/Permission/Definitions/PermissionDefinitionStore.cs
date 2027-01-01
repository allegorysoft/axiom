using System;
using System.Collections.Frozen;
using System.Collections.Immutable;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Allegory.Axiom.UnitOfWork;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;

namespace Allegory.Axiom.Permission;

public class PermissionDefinitionStore(
    ILogger<PermissionDefinitionStore> logger,
    PermissionDefinitionCacheKeyNormalizer cacheKeyNormalizer,
    HybridCache hybridCache,
    IPermissionGroupDefinitionRecordRepository repository,
    IUnitOfWorkManager unitOfWorkManager) :
    IPermissionDefinitionStore
{
    protected ILogger<PermissionDefinitionStore> Logger { get; } = logger;
    protected HybridCache HybridCache { get; } = hybridCache;
    protected IPermissionGroupDefinitionRecordRepository Repository { get; } = repository;
    protected IUnitOfWorkManager UnitOfWorkManager { get; } = unitOfWorkManager;
    protected PermissionDefinitionCacheKeyNormalizer CacheKeyNormalizer { get; } = cacheKeyNormalizer;
    protected HybridCacheEntryOptions ReadCacheOptions { get; } = new() {Expiration = TimeSpan.FromDays(1)};

    public virtual async ValueTask<ImmutableArray<PermissionGroupDefinition>> GetGroupListAsync()
    {
        var definitions = await GetGroupDefinitionListAsync();
        return definitions.Values;
    }

    public virtual async ValueTask<PermissionGroupDefinition?> FindGroupAsync(string name)
    {
        var definitions = await GetGroupDefinitionListAsync();
        definitions.TryGetValue(name, out var group);

        return group;
    }

    public virtual async ValueTask<ImmutableArray<PermissionDefinition>> GetPermissionListAsync()
    {
        var definitions = await GetPermissionDefinitionListAsync();
        return definitions.Values;
    }

    public virtual async ValueTask<PermissionDefinition?> FindPermissionAsync(string name)
    {
        var definitions = await GetPermissionDefinitionListAsync();
        definitions.TryGetValue(name, out var permission);

        return permission;
    }

    protected virtual async ValueTask<FrozenDictionary<string, PermissionGroupDefinition>> GetGroupDefinitionListAsync()
    {
        return (await GetCacheItemAsync()).Groups;
    }

    protected virtual async ValueTask<FrozenDictionary<string, PermissionDefinition>> GetPermissionDefinitionListAsync()
    {
        return (await GetCacheItemAsync()).Permissions;
    }

    protected virtual async ValueTask<PermissionDefinitionCacheItem> GetCacheItemAsync()
    {
        var cache = await HybridCache.GetOrCreateAsync(
            CacheKeyNormalizer.Key,
            this,
            static async (instance, ct) =>
            {
                using var activity = PermissionActivity.Source.StartActivity("Permission.Definitions.LoadFromDb");

                await using var uow = instance.UnitOfWorkManager.Begin(
                    cancellationToken: ct,
                    options: UnitOfWorkOptions.Suppress);

                var groups = await instance.Repository.GetDefinitionListAsync(
                    cancellationToken: CancellationToken.None);

                //instance.Logger.LogPermissionsLoadedFromDatabase();

                return new PermissionDefinitionCacheItem(groups.ToDictionary(x => x.Name));
            },
            ReadCacheOptions);

        return cache;
    }
}