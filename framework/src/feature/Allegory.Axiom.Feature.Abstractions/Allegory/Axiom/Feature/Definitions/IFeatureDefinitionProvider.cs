using System.Collections.Frozen;

namespace Allegory.Axiom.Feature;

public interface IFeatureDefinitionProvider
{
    FrozenDictionary<string, FeatureDefinition> Definitions { get; }
}