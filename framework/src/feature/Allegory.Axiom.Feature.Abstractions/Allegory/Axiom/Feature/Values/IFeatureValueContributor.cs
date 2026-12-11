using System.Collections.Generic;
using System.Collections.Immutable;
using System.Threading.Tasks;

namespace Allegory.Axiom.Feature;

public interface IFeatureValueContributor
{
    const string Configuration = "C";
    const string FeatureSet = "F";
    const string Tenant = "T";

    string Name { get; }

    ValueTask<FeatureValue?> FindAsync(FeatureDefinition definition);

    ValueTask<ImmutableDictionary<string, FeatureValue>> FindAsync(
        IReadOnlyCollection<FeatureDefinition> definitions);

    ValueTask<FeatureValue?> FindAsync(
        FeatureDefinition definition,
        FeatureValueIdentifier identifier);

    ValueTask<ImmutableDictionary<string, FeatureValue>> FindAsync(
        IReadOnlyCollection<FeatureDefinition> definitions,
        FeatureValueIdentifier identifier);
}