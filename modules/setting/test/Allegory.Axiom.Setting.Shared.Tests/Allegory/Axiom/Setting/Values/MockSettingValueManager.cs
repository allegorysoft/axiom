using System;
using System.Text.Json;
using System.Threading.Tasks;

namespace Allegory.Axiom.Setting;

file class MockSettingValueManager(IServiceProvider serviceProvider) : SettingValueManagerBase(serviceProvider)
{
    public override Task SetAsync<T>(
        SettingDefinition definition,
        SettingValueIdentifier identifier,
        T value,
        bool checkFallbackValue = true)
    {
        SettingValueStore.SetAsync(
            definition.Name,
            identifier,
            new SettingValue(JsonSerializer.SerializeToElement(value)));
        return Task.CompletedTask;
    }
}