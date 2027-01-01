using Allegory.Axiom.Caching;
using Allegory.Axiom.DependencyInjection;

namespace Allegory.Axiom.Permission;

public class PermissionDefinitionCacheKeyNormalizer(ICacheKeyNormalizer normalizer) : ISingletonService
{
    protected ICacheKeyNormalizer Normalizer { get; } = normalizer;

    public string Key { get; } = normalizer.Normalize("permissions:definitions");

    public virtual string NormalizeGroupSync(string name)
    {
        return Normalizer.Normalize($"permissions:sync:groups:{name}");
    }

    public virtual string NormalizePermissionSync(string name)
    {
        return Normalizer.Normalize($"permissions:sync:definitions:{name}");
    }
}