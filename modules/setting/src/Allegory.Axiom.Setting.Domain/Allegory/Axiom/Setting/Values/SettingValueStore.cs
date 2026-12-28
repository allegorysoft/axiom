using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Allegory.Axiom.DependencyInjection;
using Allegory.Axiom.UnitOfWork;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Options;

namespace Allegory.Axiom.Setting;

public class SettingValueStore(
    IUnitOfWorkManager unitOfWorkManager,
    ISettingValueRecordRepository repository,
    SettingValueCacheKeyNormalizer keyNormalizer,
    HybridCache hybridCache,
    IOptions<SettingOptions> options) :
    ISettingValueStore, ISingletonService
{
    protected IUnitOfWorkManager UnitOfWorkManager { get; } = unitOfWorkManager;
    protected ISettingValueRecordRepository Repository { get; } = repository;
    protected SettingValueCacheKeyNormalizer KeyNormalizer { get; } = keyNormalizer;
    protected HybridCache HybridCache { get; } = hybridCache;
    protected HybridCacheEntryOptions? CacheOptions { get; } = options.Value.SettingValue.CacheOptions;

    protected HybridCacheEntryOptions DisabledCacheOptions { get; } = new()
    {
        Flags = HybridCacheEntryFlags.DisableUnderlyingData
    };

    public virtual async ValueTask<SettingValue?> FindAsync(string name, SettingValueIdentifier identifier)
    {
        var cache = await HybridCache.GetOrCreateAsync(
            KeyNormalizer.Normalize(name, identifier),
            (instance: this, name, identifier),
            static async (state, ct) =>
            {
                using var activity = SettingActivity.Source.StartActivity("Setting.Values.Find.LoadFromDb");
                if (activity is not null)
                {
                    activity.AddTag("name", state.name);
                    activity.AddTag("identifier.name", state.identifier.Name);
                    activity.AddTag("identifier.key", state.identifier.Key);
                }

                await using var uow = state.instance.UnitOfWorkManager.Begin(
                    UnitOfWorkOptions.Suppress, cancellationToken: ct);

                var result = await state.instance.Repository.FindAsync(
                    e => e.Name == state.name &&
                         e.Identifier == state.identifier,
                    cancellationToken: CancellationToken.None);

                return result is null
                    ? new SettingValueCacheItem(null)
                    : new SettingValueCacheItem(new SettingValue(JsonElement.Parse(result.Value)));
            },
            options: CacheOptions);

        return cache.Value;
    }

    public virtual async ValueTask<ImmutableDictionary<string, SettingValue>> FindAsync(
        IEnumerable<string> names,
        SettingValueIdentifier identifier)
    {
        var dictionary = ImmutableDictionary.CreateBuilder<string, SettingValue>();
        var missingCaches = new HashSet<string>();

        foreach (var name in names)
        {
            var cache = await HybridCache.GetOrCreateAsync(
                KeyNormalizer.Normalize(name, identifier),
                static _ => ValueTask.FromResult<SettingValueCacheItem?>(null),
                DisabledCacheOptions);

            if (cache == null)
            {
                missingCaches.Add(name);
            }
            else if (cache.Value is not null)
            {
                dictionary[name] = cache.Value;
            }
        }

        await LoadMissingAsync(missingCaches, identifier, dictionary);

        return dictionary.ToImmutable();
    }

    protected virtual async Task LoadMissingAsync(
        HashSet<string> missingCaches,
        SettingValueIdentifier identifier,
        IDictionary<string, SettingValue> dictionary)
    {
        if (missingCaches.Count == 0)
        {
            return;
        }

        using var activity = SettingActivity.Source.StartActivity("Setting.Values.FindMissing.LoadFromDb");
        if (activity is not null)
        {
            activity.AddTag("count", missingCaches.Count);
            activity.AddTag("identifier.name", identifier.Name);
            activity.AddTag("identifier.key", identifier.Key);
        }

        await using var uow = UnitOfWorkManager.Begin(UnitOfWorkOptions.Suppress);

        var items = await Repository.GetListAsync(
            e => missingCaches.Contains(e.Name) && e.Identifier == identifier,
            cancellationToken: CancellationToken.None);

        foreach (var missingCache in missingCaches)
        {
            var item = items.FirstOrDefault(s => s.Name == missingCache);
            var value = item is null
                ? new SettingValueCacheItem(null)
                : new SettingValueCacheItem(new SettingValue(JsonElement.Parse(item.Value)));

            var key = KeyNormalizer.Normalize(missingCache, identifier);
            await HybridCache.SetAsync(key, value, options: CacheOptions);

            if (value.Value is not null)
            {
                dictionary[missingCache] = value.Value;
            }
        }
    }

    public virtual async Task SetAsync(string name, SettingValueIdentifier identifier, SettingValue value)
    {
        var entity = await Repository.FindAsync(e => e.Name == name && e.Identifier == identifier);

        if (entity is null)
        {
            entity = new SettingValueRecord(name, identifier, value.Value.GetRawText());
            await Repository.AddAsync(entity);
        }
        else
        {
            entity.SetValue(value.Value.GetRawText());
        }
    }

    public virtual async Task RemoveAsync(string name, SettingValueIdentifier identifier)
    {
        var entity = await Repository.FindAsync(e => e.Name == name && e.Identifier == identifier);

        if (entity is not null)
        {
            await Repository.RemoveAsync(entity);
        }
    }
}