using System.ComponentModel;

namespace Allegory.Axiom.Feature;

[ImmutableObject(true)]
public sealed record FeatureValueCacheItem(FeatureValue? Value);