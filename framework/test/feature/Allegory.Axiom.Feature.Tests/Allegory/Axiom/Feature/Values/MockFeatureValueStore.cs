using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Threading.Tasks;
using Allegory.Axiom.DependencyInjection;

namespace Allegory.Axiom.Feature;

public class MockFeatureValueStore : IFeatureValueStore, ISingletonService
{
    public ConcurrentDictionary<
        string,
        ConcurrentDictionary<FeatureValueIdentifier, FeatureValue>> Store { get; } = new();

    public ValueTask<FeatureValue?> FindAsync(string name, FeatureValueIdentifier identifier)
    {
        if (Store.TryGetValue(name, out var contributorDict) &&
            contributorDict.TryGetValue(identifier, out var value))
        {
            return ValueTask.FromResult<FeatureValue?>(value);
        }

        return ValueTask.FromResult<FeatureValue?>(null);
    }

    public ValueTask<ImmutableDictionary<string, FeatureValue>> FindAsync(
        IEnumerable<string> names,
        FeatureValueIdentifier identifier)
    {
        var builder = ImmutableDictionary.CreateBuilder<string, FeatureValue>();

        foreach (var name in names)
        {
            if (Store.TryGetValue(name, out var contributorDict) &&
                contributorDict.TryGetValue(identifier, out var value))
            {
                builder.Add(name, value);
            }
        }

        return ValueTask.FromResult(builder.ToImmutable());
    }

    public Task SetAsync(string name, FeatureValueIdentifier identifier, FeatureValue value)
    {
        var contributorDict =
            Store.GetOrAdd(name, _ => new ConcurrentDictionary<FeatureValueIdentifier, FeatureValue>());
        contributorDict[identifier] = value;
        return Task.CompletedTask;
    }

    public Task RemoveAsync(string name, FeatureValueIdentifier identifier)
    {
        if (Store.TryGetValue(name, out var contributorDict))
        {
            contributorDict.TryRemove(identifier, out _);

            if (contributorDict.IsEmpty)
            {
                Store.TryRemove(name, out _);
            }
        }

        return Task.CompletedTask;
    }
}