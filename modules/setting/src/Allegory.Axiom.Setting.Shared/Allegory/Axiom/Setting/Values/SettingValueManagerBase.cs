using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Allegory.Axiom.DependencyInjection;
using Allegory.Axiom.Security.Encryption;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Allegory.Axiom.Setting;

public abstract class SettingValueManagerBase : ISettingValueManager, ISingletonService
{
    // Provides shared read and contributor resolution logic for ISettingValueManager implementations.
    // SettingValueManager and ConsumerSettingValueManager share the same read behavior;
    // only the value-writing logic differs.

    protected SettingValueManagerBase(IServiceProvider serviceProvider)
    {
        SettingDefinitionStore = serviceProvider.GetRequiredService<ISettingDefinitionStore>();
        SettingValueStore = serviceProvider.GetRequiredService<ISettingValueStore>();
        StringEncryptionService = serviceProvider.GetRequiredService<IStringEncryptionService>();

        // ReSharper disable once VirtualMemberCallInConstructor
        Contributors = CreateContributors(
            serviceProvider,
            serviceProvider.GetRequiredService<IOptions<SettingOptions>>().Value.SettingValue);
    }

    protected ImmutableArray<ISettingValueContributor> Contributors { get; }
    protected ISettingDefinitionStore SettingDefinitionStore { get; }
    protected ISettingValueStore SettingValueStore { get; }
    protected IStringEncryptionService StringEncryptionService { get; }

    public virtual async ValueTask<SettingValue?> FindAsync(string name)
    {
        var definition = await SettingDefinitionStore.GetAsync(name);
        return await FindAsync(definition);
    }

    public virtual async ValueTask<SettingValue?> FindAsync(SettingDefinition definition)
    {
        foreach (var contributor in Contributors)
        {
            if (!IsContributorAllowed(definition, contributor.Name))
            {
                continue;
            }

            var result = await contributor.FindAsync(definition);

            if (result is null)
            {
                continue;
            }

            return definition.IsEncrypted && contributor.IsEncrypted
                ? new SettingValue(DecryptSettingValue(result))
                : result;
        }

        return null;
    }

    public virtual async ValueTask<ImmutableDictionary<string, SettingValue?>> FindAsync(
        IEnumerable<string> names)
    {
        var definitions = await SettingDefinitionStore.GetListAsync();
        return await FindAsync(definitions.Where(d => names.Contains(d.Name)));
    }

    public virtual async ValueTask<ImmutableDictionary<string, SettingValue?>> FindAsync(
        IEnumerable<SettingDefinition> definitions)
    {
        var remaining = definitions.ToList();
        var result = ImmutableDictionary.CreateBuilder<string, SettingValue?>();
        result.AddRange(remaining.Select(x => new KeyValuePair<string, SettingValue?>(x.Name, null)));

        foreach (var contributor in Contributors)
        {
            var items = remaining.Where(d => IsContributorAllowed(d, contributor.Name)).ToArray();

            if (items.Length == 0)
            {
                continue;
            }

            var contributorResult = await contributor.FindAsync(items);

            foreach (var (definitionName, value) in contributorResult)
            {
                var definition = items.Single(d => d.Name == definitionName);

                result[definitionName] = definition.IsEncrypted && contributor.IsEncrypted
                    ? new SettingValue(DecryptSettingValue(value))
                    : value;

                remaining.Remove(definition);
            }
        }

        return result.ToImmutable();
    }

    public virtual async ValueTask<SettingValue?> FindAsync(
        string name,
        SettingValueIdentifier identifier)
    {
        var definition = await SettingDefinitionStore.GetAsync(name);
        return await FindAsync(definition, identifier);
    }

    public virtual async ValueTask<SettingValue?> FindAsync(
        SettingDefinition definition,
        SettingValueIdentifier identifier)
    {
        foreach (var contributor in Contributors.SkipWhile(c => c.Name != identifier.Name))
        {
            if (!IsContributorAllowed(definition, contributor.Name))
            {
                continue;
            }

            var result = await contributor.FindAsync(definition, identifier);

            if (result is null)
            {
                continue;
            }

            return definition.IsEncrypted && contributor.IsEncrypted
                ? new SettingValue(DecryptSettingValue(result))
                : result;
        }

        return null;
    }

    public virtual async ValueTask<ImmutableDictionary<string, SettingValue?>> FindAsync(
        IEnumerable<string> names,
        SettingValueIdentifier identifier)
    {
        var definitions = await SettingDefinitionStore.GetListAsync();
        return await FindAsync(definitions.Where(d => names.Contains(d.Name)), identifier);
    }

    public virtual async ValueTask<ImmutableDictionary<string, SettingValue?>> FindAsync(
        IEnumerable<SettingDefinition> definitions,
        SettingValueIdentifier identifier)
    {
        var remaining = definitions.ToList();
        var result = ImmutableDictionary.CreateBuilder<string, SettingValue?>();
        result.AddRange(remaining.Select(x => new KeyValuePair<string, SettingValue?>(x.Name, null)));

        foreach (var contributor in Contributors.SkipWhile(c => c.Name != identifier.Name))
        {
            var items = remaining.Where(d => IsContributorAllowed(d, contributor.Name)).ToArray();

            if (items.Length == 0)
            {
                continue;
            }

            var contributorResult = await contributor.FindAsync(items, identifier);

            foreach (var (definitionName, value) in contributorResult)
            {
                var definition = items.Single(d => d.Name == definitionName);

                result[definitionName] = definition.IsEncrypted && contributor.IsEncrypted
                    ? new SettingValue(DecryptSettingValue(value))
                    : value;

                remaining.Remove(definition);
            }
        }

        return result.ToImmutable();
    }

    public virtual async Task SetAsync<T>(
        string name,
        SettingValueIdentifier identifier,
        T value,
        bool checkFallbackValue = true)
    {
        var definition = await SettingDefinitionStore.GetAsync(name);
        await SetAsync(definition, identifier, value, checkFallbackValue);
    }

    public abstract Task SetAsync<T>(
        SettingDefinition definition,
        SettingValueIdentifier identifier,
        T value,
        bool checkFallbackValue = true);

    protected virtual bool IsContributorAllowed(SettingDefinition definition, string contributorName)
    {
        return definition.Contributors.Count == 0 ||
               definition.Contributors.Contains(contributorName) ||
               contributorName == DefaultSettingValueContributor.ContributorName;
    }

    protected virtual JsonElement DecryptSettingValue(SettingValue value)
    {
        var decrypted = StringEncryptionService.Decrypt(value.Value.GetString()!);
        return JsonElement.Parse(decrypted);
    }

    protected virtual ImmutableArray<ISettingValueContributor> CreateContributors(
        IServiceProvider serviceProvider,
        SettingValueOptions options)
    {
        var builder = ImmutableArray.CreateBuilder<ISettingValueContributor>(options.Contributors.Count);
        foreach (var contributor in options.Contributors.Reverse())
        {
            builder.Add(
                (ISettingValueContributor) ActivatorUtilities.CreateInstance(serviceProvider, contributor));
        }

        builder.Add(Activator.CreateInstance<DefaultSettingValueContributor>());

        var duplicate = builder
            .GroupBy(x => x.Name)
            .Where(x => x.Count() > 1)
            .Select(x => x.Key)
            .ToArray();

        if (duplicate.Length > 0)
        {
            throw new InvalidOperationException(
                $"Duplicate setting value contributor names: {string.Join(", ", duplicate)}");
        }

        return builder.ToImmutable();
    }
}