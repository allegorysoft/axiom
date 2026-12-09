using System.Collections.Generic;
using System.Collections.Immutable;
using System.Threading.Tasks;

namespace Allegory.Axiom.Feature;

public interface IFeatureValueStore
{
    ValueTask<FeatureValue?> FindAsync(string name, FeatureValueIdentifier identifier);

    ValueTask<ImmutableDictionary<string, FeatureValue>> FindAsync(
        IEnumerable<string> names,
        FeatureValueIdentifier identifier);

    Task SetAsync(string name, FeatureValueIdentifier identifier, FeatureValue value);

    Task RemoveAsync(string name, FeatureValueIdentifier identifier);
}