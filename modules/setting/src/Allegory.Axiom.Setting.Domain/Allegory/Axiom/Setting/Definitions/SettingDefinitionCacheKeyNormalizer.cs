using Allegory.Axiom.Caching;
using Allegory.Axiom.DependencyInjection;

namespace Allegory.Axiom.Setting;

public class SettingDefinitionCacheKeyNormalizer(
    ICacheKeyNormalizer normalizer) :
    ISingletonService
{
    public string Key { get; } = normalizer.Normalize("settings:definitions");
}