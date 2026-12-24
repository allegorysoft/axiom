using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;
using Allegory.Axiom.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Allegory.Axiom.Feature;

public abstract class FeatureValueManagerBase : IFeatureValueManager, ISingletonService
{
    // Provides shared read and contributor resolution logic for IFeatureValueManager implementations.
    // FeatureValueManager and ConsumerFeatureValueManager share the same read behavior;
    // only the value-writing logic differs.

    protected FeatureValueManagerBase(IServiceProvider serviceProvider)
    {
        FeatureDefinitionStore = serviceProvider.GetRequiredService<IFeatureDefinitionStore>();
        FeatureValueStore = serviceProvider.GetRequiredService<IFeatureValueStore>();

        // ReSharper disable once VirtualMemberCallInConstructor
        Contributors = CreateContributors(
            serviceProvider,
            serviceProvider.GetRequiredService<IOptions<FeatureOptions>>().Value.FeatureValue);
    }

    protected ImmutableArray<IFeatureValueContributor> Contributors { get; }
    protected IFeatureDefinitionStore FeatureDefinitionStore { get; }
    protected IFeatureValueStore FeatureValueStore { get; }

    public virtual async ValueTask<FeatureValue?> FindAsync(string name)
    {
        var definition = await FeatureDefinitionStore.GetAsync(name);
        return await FindAsync(definition);
    }

    public virtual async ValueTask<FeatureValue?> FindAsync(FeatureDefinition definition)
    {
        foreach (var contributor in Contributors)
        {
            var result = await contributor.FindAsync(definition);

            if (result is null)
            {
                continue;
            }

            return result;
        }

        return null;
    }

    public virtual async ValueTask<ImmutableDictionary<string, FeatureValue?>> FindAsync(
        IEnumerable<string> names)
    {
        var definitions = await FeatureDefinitionStore.GetListAsync();
        return await FindAsync(definitions.Where(d => names.Contains(d.Name)));
    }

    public virtual async ValueTask<ImmutableDictionary<string, FeatureValue?>> FindAsync(
        IEnumerable<FeatureDefinition> definitions)
    {
        var remaining = definitions.ToList();
        var result = ImmutableDictionary.CreateBuilder<string, FeatureValue?>();
        result.AddRange(remaining.Select(x => new KeyValuePair<string, FeatureValue?>(x.Name, null)));

        foreach (var contributor in Contributors)
        {
            var contributorResult = await contributor.FindAsync(remaining);

            foreach (var (definitionName, value) in contributorResult)
            {
                var definition = remaining.Single(d => d.Name == definitionName);

                result[definitionName] = value;

                remaining.Remove(definition);
            }
        }

        return result.ToImmutable();
    }

    public virtual async ValueTask<FeatureValue?> FindAsync(
        string name,
        FeatureValueIdentifier identifier)
    {
        var definition = await FeatureDefinitionStore.GetAsync(name);
        return await FindAsync(definition, identifier);
    }

    public virtual async ValueTask<FeatureValue?> FindAsync(
        FeatureDefinition definition,
        FeatureValueIdentifier identifier)
    {
        foreach (var contributor in Contributors.SkipWhile(c => c.Name != identifier.Name))
        {
            var result = await contributor.FindAsync(definition, identifier);

            if (result is null)
            {
                continue;
            }

            return result;
        }

        return null;
    }

    public virtual async ValueTask<ImmutableDictionary<string, FeatureValue?>> FindAsync(
        IEnumerable<string> names,
        FeatureValueIdentifier identifier)
    {
        var definitions = await FeatureDefinitionStore.GetListAsync();
        return await FindAsync(definitions.Where(d => names.Contains(d.Name)), identifier);
    }

    public virtual async ValueTask<ImmutableDictionary<string, FeatureValue?>> FindAsync(
        IEnumerable<FeatureDefinition> definitions,
        FeatureValueIdentifier identifier)
    {
        var remaining = definitions.ToList();
        var result = ImmutableDictionary.CreateBuilder<string, FeatureValue?>();
        result.AddRange(remaining.Select(x => new KeyValuePair<string, FeatureValue?>(x.Name, null)));

        foreach (var contributor in Contributors.SkipWhile(c => c.Name != identifier.Name))
        {
            var contributorResult = await contributor.FindAsync(remaining, identifier);

            foreach (var (definitionName, value) in contributorResult)
            {
                var definition = remaining.Single(d => d.Name == definitionName);

                result[definitionName] = value;

                remaining.Remove(definition);
            }
        }

        return result.ToImmutable();
    }

    public async Task SetAsync<T>(
        string name,
        FeatureValueIdentifier identifier,
        T value,
        bool checkFallbackValue = true)
    {
        var definition = await FeatureDefinitionStore.GetAsync(name);
        await SetAsync(definition, identifier, value, checkFallbackValue);
    }

    public abstract Task SetAsync<T>(
        FeatureDefinition definition,
        FeatureValueIdentifier identifier,
        T value,
        bool checkFallbackValue = true);

    protected virtual ImmutableArray<IFeatureValueContributor> CreateContributors(
        IServiceProvider serviceProvider,
        FeatureValueOptions options)
    {
        var builder = ImmutableArray.CreateBuilder<IFeatureValueContributor>(options.Contributors.Count);
        foreach (var contributor in options.Contributors.Reverse())
        {
            builder.Add(
                (IFeatureValueContributor) ActivatorUtilities.CreateInstance(serviceProvider, contributor));
        }

        builder.Add(Activator.CreateInstance<DefaultFeatureValueContributor>());

        var duplicate = builder
            .GroupBy(x => x.Name)
            .Where(x => x.Count() > 1)
            .Select(x => x.Key)
            .ToArray();

        if (duplicate.Length > 0)
        {
            throw new InvalidOperationException(
                $"Duplicate feature value contributor names: {string.Join(", ", duplicate)}");
        }

        return builder.ToImmutable();
    }
}