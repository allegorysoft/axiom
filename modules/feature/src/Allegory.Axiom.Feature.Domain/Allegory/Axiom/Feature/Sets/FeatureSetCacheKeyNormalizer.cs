using System;
using Allegory.Axiom.Caching;
using Allegory.Axiom.DependencyInjection;

namespace Allegory.Axiom.Feature;

public class FeatureSetCacheKeyNormalizer(ICacheKeyNormalizer normalizer) : ISingletonService
{
    protected ICacheKeyNormalizer Normalizer { get; } = normalizer;

    public virtual string NormalizeAssignment(Guid tenantId)
    {
        return Normalizer.Normalize($"features:assignments:{tenantId}");
    }
}
