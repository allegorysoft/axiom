using System;
using Allegory.Axiom.Domain.Entities;

namespace Allegory.Axiom.Feature;

public class FeatureSetRecord : AggregateRoot<Guid>
{
    public static int MaxNameLength { get; set; } = 128;

    protected FeatureSetRecord() { }

    public FeatureSetRecord(string name)
    {
        SetName(name);
    }

    public string Name { get; protected set; } = null!;

    public void SetName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(name.Length, MaxNameLength);

        Name = name;
    }
}