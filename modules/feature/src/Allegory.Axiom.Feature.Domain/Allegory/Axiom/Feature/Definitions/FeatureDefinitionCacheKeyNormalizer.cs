using Allegory.Axiom.Caching;
using Allegory.Axiom.DependencyInjection;

namespace Allegory.Axiom.Feature;

public class FeatureDefinitionCacheKeyNormalizer(ICacheKeyNormalizer normalizer) : ISingletonService
{
    protected ICacheKeyNormalizer Normalizer { get; } = normalizer;

    public string Key { get; } = normalizer.Normalize("features:definitions");

    public virtual string NormalizeSync(string name)
    {
        return Normalizer.Normalize($"features:sync:{name}");
    }
}