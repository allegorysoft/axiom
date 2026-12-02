using Allegory.Axiom.Caching;
using Allegory.Axiom.DependencyInjection;

namespace Allegory.Axiom.Localization;

public class LocalizationCacheKeyNormalizer(ICacheKeyNormalizer normalizer) : ISingletonService
{
    public string ResourcesKey { get; } = normalizer.Normalize("localizations:resources");

    protected ICacheKeyNormalizer Normalizer { get; } = normalizer;

    public virtual string Normalize(string resource, string culture)
    {
        return Normalizer.Normalize($"localizations:translations:{resource}:{culture}");
    }

    public virtual string NormalizeSync(string resource, string culture)
    {
        return Normalizer.Normalize($"localizations:sync:{resource}:{culture}");
    }
}