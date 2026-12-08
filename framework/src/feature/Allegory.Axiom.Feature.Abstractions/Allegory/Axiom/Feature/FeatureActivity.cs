using System.Diagnostics;

namespace Allegory.Axiom.Feature;

public static class FeatureActivity
{
    public const string Name = "Allegory.Axiom.Feature";
    public static readonly ActivitySource Source = new(Name);
}