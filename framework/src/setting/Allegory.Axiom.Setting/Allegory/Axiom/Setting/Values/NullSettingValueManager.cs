using System.Collections.Generic;
using System.Collections.Immutable;
using System.Threading.Tasks;
using Allegory.Axiom.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Allegory.Axiom.Setting;

[Dependency(Strategy = RegistrationStrategy.TryAdd)]
public class NullSettingValueManager(
    ILogger<NullSettingValueManager> logger) :
    ISettingValueManager, ISingletonService
{
    protected ILogger<NullSettingValueManager> Logger { get; } = logger;

    public ValueTask<SettingValue?> FindAsync(string name)
    {
        Logger.LogError(
            "Setting value manager is not configured. Cannot retrieve setting {SettingName}", name);

        return ValueTask.FromResult<SettingValue?>(null);
    }

    public ValueTask<SettingValue?> FindAsync(SettingDefinition definition)
    {
        Logger.LogError(
            "Setting value manager is not configured. Cannot retrieve setting {SettingName}", definition.Name);

        return ValueTask.FromResult<SettingValue?>(null);
    }

    public ValueTask<ImmutableDictionary<string, SettingValue?>> FindAsync(IEnumerable<string> names)
    {
        Logger.LogError("Setting value manager is not configured. Cannot retrieve settings");

        return ValueTask.FromResult(ImmutableDictionary<string, SettingValue?>.Empty);
    }

    public ValueTask<ImmutableDictionary<string, SettingValue?>> FindAsync(
        IEnumerable<SettingDefinition> definitions)
    {
        Logger.LogError("Setting value manager is not configured. Cannot retrieve settings");

        return ValueTask.FromResult(ImmutableDictionary<string, SettingValue?>.Empty);
    }

    public ValueTask<SettingValue?> FindAsync(string name, SettingValueIdentifier identifier)
    {
        Logger.LogError(
            "Setting value manager is not configured. Cannot retrieve setting {SettingName} for {Identifier}",
            name,
            identifier);

        return ValueTask.FromResult<SettingValue?>(null);
    }

    public ValueTask<SettingValue?> FindAsync(
        SettingDefinition definition,
        SettingValueIdentifier identifier)
    {
        Logger.LogError(
            "Setting value manager is not configured. Cannot retrieve setting {SettingName} for {Identifier}",
            definition.Name,
            identifier);

        return ValueTask.FromResult<SettingValue?>(null);
    }

    public ValueTask<ImmutableDictionary<string, SettingValue?>> FindAsync(
        IEnumerable<string> names,
        SettingValueIdentifier identifier)
    {
        Logger.LogError(
            "Setting value manager is not configured. Cannot retrieve settings for {Identifier}", identifier);

        return ValueTask.FromResult(ImmutableDictionary<string, SettingValue?>.Empty);
    }

    public ValueTask<ImmutableDictionary<string, SettingValue?>> FindAsync(
        IEnumerable<SettingDefinition> definitions,
        SettingValueIdentifier identifier)
    {
        Logger.LogError(
            "Setting value manager is not configured. Cannot retrieve settings for {Identifier}", identifier);

        return ValueTask.FromResult(ImmutableDictionary<string, SettingValue?>.Empty);
    }

    public Task SetAsync<T>(
        string name,
        SettingValueIdentifier identifier,
        T value,
        bool checkFallbackValue = true)
    {
        Logger.LogError(
            "Setting value manager is not configured. Cannot persist setting {SettingName} for {Identifier}",
            name,
            identifier);

        return Task.CompletedTask;
    }

    public Task SetAsync<T>(
        SettingDefinition definition,
        SettingValueIdentifier identifier,
        T value,
        bool checkFallbackValue = true)
    {
        Logger.LogError(
            "Setting value manager is not configured. Cannot persist setting {SettingName} for {Identifier}",
            definition.Name,
            identifier);

        return Task.CompletedTask;
    }
}