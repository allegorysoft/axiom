using System.Collections.Generic;
using System.Collections.Immutable;
using System.Threading.Tasks;
using Allegory.Axiom.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Allegory.Axiom.Feature;

[Dependency(Strategy = RegistrationStrategy.TryAdd)]
public class NullFeatureValueStore(
    ILogger<NullFeatureValueStore> logger) :
    IFeatureValueStore, ISingletonService
{
    public ILogger<NullFeatureValueStore> Logger { get; } = logger;

    public ValueTask<FeatureValue?> FindAsync(string name, FeatureValueIdentifier identifier)
    {
        Logger.LogError(
            "Feature value store is not configured. Cannot retrieve setting {FeatureName} for {Identifier}",
            name,
            identifier);

        return ValueTask.FromResult<FeatureValue?>(null);
    }

    public ValueTask<ImmutableDictionary<string, FeatureValue>> FindAsync(
        IEnumerable<string> names,
        FeatureValueIdentifier identifier)
    {
        Logger.LogError(
            "Feature value store is not configured. Cannot retrieve settings for {Identifier}", identifier);

        return ValueTask.FromResult(ImmutableDictionary<string, FeatureValue>.Empty);
    }

    public Task SetAsync(string name, FeatureValueIdentifier identifier, FeatureValue value)
    {
        Logger.LogError(
            "Feature value store is not configured. Cannot persist setting {FeatureName} for {Identifier}",
            name,
            identifier);

        return Task.CompletedTask;
    }

    public Task RemoveAsync(string name, FeatureValueIdentifier identifier)
    {
        Logger.LogError(
            "Feature value store is not configured. Cannot remove setting {FeatureName} for {Identifier}",
            name,
            identifier);

        return Task.CompletedTask;
    }
}