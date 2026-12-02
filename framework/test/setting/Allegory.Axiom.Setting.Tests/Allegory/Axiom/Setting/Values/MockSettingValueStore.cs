using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Threading.Tasks;
using Allegory.Axiom.DependencyInjection;

namespace Allegory.Axiom.Setting;

public class MockSettingValueStore : ISettingValueStore, ISingletonService
{
    public ConcurrentDictionary<
        string,
        ConcurrentDictionary<SettingValueIdentifier, SettingValue>> Store { get; } = new();

    public ValueTask<SettingValue?> FindAsync(string name, SettingValueIdentifier identifier)
    {
        if (Store.TryGetValue(name, out var contributorDict) &&
            contributorDict.TryGetValue(identifier, out var value))
        {
            return ValueTask.FromResult<SettingValue?>(value);
        }

        return ValueTask.FromResult<SettingValue?>(null);
    }

    public ValueTask<ImmutableDictionary<string, SettingValue>> FindAsync(
        IEnumerable<string> names,
        SettingValueIdentifier identifier)
    {
        var builder = ImmutableDictionary.CreateBuilder<string, SettingValue>();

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

    public Task SetAsync(string name, SettingValueIdentifier identifier, SettingValue value)
    {
        var contributorDict =
            Store.GetOrAdd(name, _ => new ConcurrentDictionary<SettingValueIdentifier, SettingValue>());
        contributorDict[identifier] = value;
        return Task.CompletedTask;
    }

    public Task RemoveAsync(string name, SettingValueIdentifier identifier)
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