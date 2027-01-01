using Allegory.Axiom.Caching;
using Allegory.Axiom.DependencyInjection;

namespace Allegory.Axiom.Setting;

public class SettingDefinitionCacheKeyNormalizer(ICacheKeyNormalizer normalizer) : ISingletonService
{
    protected ICacheKeyNormalizer Normalizer { get; } = normalizer;

    public string Key { get; } = normalizer.Normalize("settings:definitions");

    public virtual string NormalizeSync(string name)
    {
        return Normalizer.Normalize($"settings:sync:{name}");
    }
}