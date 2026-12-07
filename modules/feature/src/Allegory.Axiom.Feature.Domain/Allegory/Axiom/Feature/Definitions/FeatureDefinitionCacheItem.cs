using System.Collections.Frozen;
using System.ComponentModel;

namespace Allegory.Axiom.Feature;

[ImmutableObject(true)]
public sealed class FeatureDefinitionCacheItem
{
    public FrozenDictionary<string, FeatureDefinition> Definitions { get; init; } = null!;
}