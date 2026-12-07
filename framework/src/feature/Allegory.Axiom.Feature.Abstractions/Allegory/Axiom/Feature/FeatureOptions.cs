using System.Collections.Generic;
using Allegory.Axiom.Extensibility;

namespace Allegory.Axiom.Feature;

public class FeatureOptions : IExtraProperties
{
    public FeatureValueOptions FeatureValue { get; set; } = new();
    public IDictionary<string, object> ExtraProperties { get; } = new Dictionary<string, object>();
}