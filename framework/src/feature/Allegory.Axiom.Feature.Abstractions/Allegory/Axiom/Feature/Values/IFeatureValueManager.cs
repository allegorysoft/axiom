using System.Collections.Generic;
using System.Collections.Immutable;
using System.Threading.Tasks;

namespace Allegory.Axiom.Feature;

public interface IFeatureValueManager
{
    /// <summary>Finds feature values using the current execution context.</summary>
    ValueTask<FeatureValue?> FindAsync(string name);

    /// <inheritdoc cref="FindAsync(string)" />
    ValueTask<FeatureValue?> FindAsync(FeatureDefinition definition);

    /// <inheritdoc cref="FindAsync(string)" />
    ValueTask<ImmutableDictionary<string, FeatureValue?>> FindAsync(IEnumerable<string> names);

    /// <inheritdoc cref="FindAsync(string)" />
    ValueTask<ImmutableDictionary<string, FeatureValue?>> FindAsync(IEnumerable<FeatureDefinition> definitions);

    /// <summary>Finds feature values starting from the specified identifier and following the fallback chain.</summary>
    ValueTask<FeatureValue?> FindAsync(
        string name,
        FeatureValueIdentifier identifier);

    /// <inheritdoc cref="FindAsync(string, FeatureValueIdentifier)" />
    ValueTask<FeatureValue?> FindAsync(
        FeatureDefinition definition,
        FeatureValueIdentifier identifier);

    /// <inheritdoc cref="FindAsync(string, FeatureValueIdentifier)" />
    ValueTask<ImmutableDictionary<string, FeatureValue?>> FindAsync(
        IEnumerable<string> names,
        FeatureValueIdentifier identifier);

    /// <inheritdoc cref="FindAsync(string, FeatureValueIdentifier)" />
    ValueTask<ImmutableDictionary<string, FeatureValue?>> FindAsync(
        IEnumerable<FeatureDefinition> definitions,
        FeatureValueIdentifier identifier);

    /// <summary> Sets a feature value for the specified identifier.</summary>
    Task SetAsync<T>(
        string name,
        FeatureValueIdentifier identifier,
        T value,
        bool checkFallbackValue = true);

    /// <inheritdoc cref="SetAsync{T}(string, FeatureValueIdentifier, T, bool)" />
    Task SetAsync<T>(
        FeatureDefinition definition,
        FeatureValueIdentifier identifier,
        T value,
        bool checkFallbackValue = true);
}