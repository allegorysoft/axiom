using System;

namespace Allegory.Axiom.AspNetCore;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class ParentTagAttribute(string name, string? summary = null) : Attribute
{
    public string Name { get; } = name;
    public string Summary { get; } = summary ?? name;
}