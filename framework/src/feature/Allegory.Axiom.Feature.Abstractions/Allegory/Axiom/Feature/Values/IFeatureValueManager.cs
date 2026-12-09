using System.Collections.Generic;
using System.Collections.Immutable;
using System.Threading.Tasks;

namespace Allegory.Axiom.Feature;

public interface IFeatureValueManager
{
    ValueTask<T?> FindAsync<T>(string name);
    ValueTask<T?> FindAsync<T>(FeatureDefinition definition);
    ValueTask<FeatureValue?> FindAsync(string name);
    ValueTask<FeatureValue?> FindAsync(FeatureDefinition definition);

    ValueTask<ImmutableDictionary<string, FeatureValue?>> FindAsync(IEnumerable<string> names);
    ValueTask<ImmutableDictionary<string, FeatureValue?>> FindAsync(IEnumerable<FeatureDefinition> definitions);

    Task SetAsync<T>(
        string name,
        FeatureValueIdentifier identifier,
        T value,
        bool checkFallbackValue = true);

    Task SetAsync<T>(
        FeatureDefinition definition,
        FeatureValueIdentifier identifier,
        T value,
        bool checkFallbackValue = true);
}