using System;
using Allegory.Axiom.DependencyInjection;
using Allegory.Axiom.Feature;

namespace DefaultNamespace;

public class WebApp2FeatureDefinitionContributor : IFeatureDefinitionContributor, ISingletonService
{
    public void Contribute(FeatureDefinitionContext context)
    {
        context.Add(new FeatureDefinition("WebApp2-Private", FeatureValue.Create(1)));

        context.Add(FeatureDefinition.Create("WebApp2-Bool", true, isPublic: true));
        context.Add(FeatureDefinition.Create("WebApp2-String", "string-value", isPublic: true));
        context.Add(FeatureDefinition.Create("WebApp2-Datetime", DateTime.MinValue, isPublic: true));
        context.Add(FeatureDefinition.Create("WebApp2-Complex", new WebApp2ComplexFeature
        {
            Host = "127.0.0.1",
            Port = 1234
        }, isPublic: true));
    }
}

public class WebApp2ComplexFeature
{
    public string Host { get; set; } = null!;
    public int Port { get; set; }
}