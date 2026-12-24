using System;

namespace Allegory.Axiom.Feature;

public record FeatureSet
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;

    public FeatureSet() { }

    public FeatureSet(Guid id, string name)
    {
        Id = id;
        Name = name;
    }
}