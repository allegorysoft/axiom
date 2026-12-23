using System;
using System.Text.Json;
using System.Threading.Tasks;

namespace Allegory.Axiom.Feature;

file class MockFeatureValueManager(IServiceProvider serviceProvider) : FeatureValueManagerBase(serviceProvider)
{
    public override Task SetAsync<T>(
        FeatureDefinition definition,
        FeatureValueIdentifier identifier,
        T value,
        bool checkFallbackValue = true)
    {
        FeatureValueStore.SetAsync(
            definition.Name,
            identifier,
            new FeatureValue(JsonSerializer.SerializeToElement(value)));
        return Task.CompletedTask;
    }
}