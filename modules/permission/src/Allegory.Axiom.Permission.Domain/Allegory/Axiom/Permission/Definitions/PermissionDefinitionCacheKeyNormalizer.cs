using Allegory.Axiom.Caching;
using Allegory.Axiom.DependencyInjection;

namespace Allegory.Axiom.Permission;

public class PermissionDefinitionCacheKeyNormalizer(ICacheKeyNormalizer normalizer) : ISingletonService
{
    public string Key { get; } = normalizer.Normalize("permissions:definitions");
}