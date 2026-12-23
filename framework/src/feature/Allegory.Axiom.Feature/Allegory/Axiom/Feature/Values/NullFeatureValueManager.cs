using System.Collections.Generic;
using System.Collections.Immutable;
using System.Threading.Tasks;
using Allegory.Axiom.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Allegory.Axiom.Feature;

[Dependency(Strategy = RegistrationStrategy.TryAdd)]
public class NullFeatureValueManager(
    ILogger<NullFeatureValueManager> logger) :
    IFeatureValueManager, ISingletonService
{
    public ILogger<NullFeatureValueManager> Logger { get; } = logger;

    public ValueTask<FeatureValue?> FindAsync(string name)
    {
        Logger.LogError(
            "Feature value manager is not configured. Cannot retrieve feature {FeatureName}", name);

        return ValueTask.FromResult<FeatureValue?>(null);
    }

    public ValueTask<FeatureValue?> FindAsync(FeatureDefinition definition)
    {
        Logger.LogError(
            "Feature value manager is not configured. Cannot retrieve feature {FeatureName}", definition.Name);

        return ValueTask.FromResult<FeatureValue?>(null);
    }

    public ValueTask<ImmutableDictionary<string, FeatureValue?>> FindAsync(IEnumerable<string> names)
    {
        Logger.LogError("Feature value manager is not configured. Cannot retrieve features");

        return ValueTask.FromResult(ImmutableDictionary<string, FeatureValue?>.Empty);
    }

    public ValueTask<ImmutableDictionary<string, FeatureValue?>> FindAsync(
        IEnumerable<FeatureDefinition> definitions)
    {
        Logger.LogError("Feature value manager is not configured. Cannot retrieve features");

        return ValueTask.FromResult(ImmutableDictionary<string, FeatureValue?>.Empty);
    }

    public ValueTask<FeatureValue?> FindAsync(string name, FeatureValueIdentifier identifier)
    {
        Logger.LogError(
            "Feature value manager is not configured. Cannot retrieve feature {FeatureName} for {Identifier}",
            name,
            identifier);

        return ValueTask.FromResult<FeatureValue?>(null);
    }

    public ValueTask<FeatureValue?> FindAsync(
        FeatureDefinition definition,
        FeatureValueIdentifier identifier)
    {
        Logger.LogError(
            "Feature value manager is not configured. Cannot retrieve feature {FeatureName} for {Identifier}",
            definition.Name,
            identifier);

        return ValueTask.FromResult<FeatureValue?>(null);
    }

    public ValueTask<ImmutableDictionary<string, FeatureValue?>> FindAsync(
        IEnumerable<string> names,
        FeatureValueIdentifier identifier)
    {
        Logger.LogError(
            "Feature value manager is not configured. Cannot retrieve features for {Identifier}", identifier);

        return ValueTask.FromResult(ImmutableDictionary<string, FeatureValue?>.Empty);
    }

    public ValueTask<ImmutableDictionary<string, FeatureValue?>> FindAsync(
        IEnumerable<FeatureDefinition> definitions,
        FeatureValueIdentifier identifier)
    {
        Logger.LogError(
            "Feature value manager is not configured. Cannot retrieve features for {Identifier}", identifier);

        return ValueTask.FromResult(ImmutableDictionary<string, FeatureValue?>.Empty);
    }

    public Task SetAsync<T>(
        string name,
        FeatureValueIdentifier identifier,
        T value,
        bool checkFallbackValue = true)
    {
        Logger.LogError(
            "Feature value manager is not configured. Cannot persist feature {FeatureName} for {Identifier}",
            name,
            identifier);

        return Task.CompletedTask;
    }

    public Task SetAsync<T>(
        FeatureDefinition definition,
        FeatureValueIdentifier identifier,
        T value,
        bool checkFallbackValue = true)
    {
        Logger.LogError(
            "Feature value manager is not configured. Cannot persist feature {FeatureName} for {Identifier}",
            definition.Name,
            identifier);

        return Task.CompletedTask;
    }
}