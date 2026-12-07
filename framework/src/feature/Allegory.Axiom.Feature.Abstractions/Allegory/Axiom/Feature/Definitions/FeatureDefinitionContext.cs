using System.Collections.Generic;

namespace Allegory.Axiom.Feature;

public class FeatureDefinitionContext
{
    public Dictionary<string, FeatureDefinition> Definitions { get; } = new();

    public void Add(params IEnumerable<FeatureDefinition> definitions)
    {
        foreach (var definition in definitions)
        {
            Definitions.Add(definition.Name, definition);
        }
    }
}