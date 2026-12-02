using System.Collections.Generic;

namespace Allegory.Axiom.Setting;

public class SettingDefinitionContext
{
    public Dictionary<string, SettingDefinition> Definitions { get; } = new();

    public void Add(params IEnumerable<SettingDefinition> definitions)
    {
        foreach (var definition in definitions)
        {
            Definitions.Add(definition.Name, definition);
        }
    }
}