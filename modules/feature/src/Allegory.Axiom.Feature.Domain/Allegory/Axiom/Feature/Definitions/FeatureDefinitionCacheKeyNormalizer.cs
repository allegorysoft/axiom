using Allegory.Axiom.Caching;
using Allegory.Axiom.DependencyInjection;

namespace Allegory.Axiom.Feature;

public class FeatureDefinitionCacheKeyNormalizer(ICacheKeyNormalizer normalizer) : ISingletonService
{
    public string Key { get; } = normalizer.Normalize("features:definitions");
}