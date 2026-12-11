using System.Collections.Generic;
using System.Collections.Immutable;
using System.Threading.Tasks;

namespace Allegory.Axiom.Setting;

public interface ISettingValueManager
{
    /// <summary>Finds setting values using the current execution context.</summary>
    ValueTask<SettingValue?> FindAsync(string name);

    /// <inheritdoc cref="FindAsync(string)" />
    ValueTask<SettingValue?> FindAsync(SettingDefinition definition);

    /// <inheritdoc cref="FindAsync(string)" />
    ValueTask<ImmutableDictionary<string, SettingValue?>> FindAsync(IEnumerable<string> names);

    /// <inheritdoc cref="FindAsync(string)" />
    ValueTask<ImmutableDictionary<string, SettingValue?>> FindAsync(IEnumerable<SettingDefinition> definitions);

    /// <summary>Finds setting values starting from the specified identifier and following the fallback chain.</summary>
    ValueTask<SettingValue?> FindAsync(
        string name,
        SettingValueIdentifier identifier);

    /// <inheritdoc cref="FindAsync(string, SettingValueIdentifier)" />
    ValueTask<SettingValue?> FindAsync(
        SettingDefinition definition,
        SettingValueIdentifier identifier);

    /// <inheritdoc cref="FindAsync(string, SettingValueIdentifier)" />
    ValueTask<ImmutableDictionary<string, SettingValue?>> FindAsync(
        IEnumerable<string> names,
        SettingValueIdentifier identifier);

    /// <inheritdoc cref="FindAsync(string, SettingValueIdentifier)" />
    ValueTask<ImmutableDictionary<string, SettingValue?>> FindAsync(
        IEnumerable<SettingDefinition> definitions,
        SettingValueIdentifier identifier);

    /// <summary> Sets a setting value for the specified identifier.</summary>
    Task SetAsync<T>(
        string name,
        SettingValueIdentifier identifier,
        T value,
        bool checkFallbackValue = true);

    /// <inheritdoc cref="SetAsync{T}(string, SettingValueIdentifier, T, bool)" />
    Task SetAsync<T>(
        SettingDefinition definition,
        SettingValueIdentifier identifier,
        T value,
        bool checkFallbackValue = true);
}