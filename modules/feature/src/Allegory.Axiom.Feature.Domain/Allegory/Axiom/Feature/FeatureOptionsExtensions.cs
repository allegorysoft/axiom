using Allegory.Axiom.Extensibility;
using Microsoft.Extensions.Caching.Hybrid;

namespace Allegory.Axiom.Feature;

public static class FeatureOptionsExtensions
{
    internal const string FeatureValueCacheOptions = "Cache";

    extension(FeatureValueOptions options)
    {
        public HybridCacheEntryOptions? CacheOptions
        {
            get => options.TryGetProperty<HybridCacheEntryOptions?>(FeatureValueCacheOptions);
            set => options.SetProperty(FeatureValueCacheOptions, value);
        }
    }
}