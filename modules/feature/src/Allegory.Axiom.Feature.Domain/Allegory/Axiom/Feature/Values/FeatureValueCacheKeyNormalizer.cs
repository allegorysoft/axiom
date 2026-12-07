using Allegory.Axiom.Caching;
using Allegory.Axiom.DependencyInjection;

namespace Allegory.Axiom.Feature;

public class FeatureValueCacheKeyNormalizer(ICacheKeyNormalizer keyNormalizer) : ISingletonService
{
    protected ICacheKeyNormalizer KeyNormalizer { get; } = keyNormalizer;

    public virtual string Normalize(string name, FeatureValueIdentifier identifier)
    {
        return KeyNormalizer.Normalize($"features:values:{name}:{identifier.Name}:{identifier.Key ?? "<null>"}");
    }
}