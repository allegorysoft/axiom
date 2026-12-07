using System;
using Allegory.Axiom.DependencyInjection;
using Allegory.Axiom.Feature;

namespace DefaultNamespace;

public class WebApp1FeatureDefinitionContributor : IFeatureDefinitionContributor, ISingletonService
{
    public void Contribute(FeatureDefinitionContext context)
    {
        context.Add(new FeatureDefinition("WebApp1-Private", FeatureValue.Create(1)));

        context.Add(FeatureDefinition.Create("WebApp1-Bool", true, isPublic: true));
        context.Add(FeatureDefinition.Create("WebApp1-String", "string-value", isPublic: true));
        context.Add(FeatureDefinition.Create("WebApp1-Datetime", DateTime.MinValue, isPublic: true));
        context.Add(FeatureDefinition.Create("WebApp1-Complex", new WebApp1ComplexFeature
        {
            AllowedExtensions = ["xml"],
            MaxUserCount = 1234
        }, isPublic: true));
    }

    public void PostContribute(FeatureDefinitionContext context)
    {
        if (context.Definitions.TryGetValue("WebApp1-Private", out var privateFeature))
        {
            context.Definitions["WebApp1-Private"] = privateFeature.Clone(isPublic: true);
        }
    }
}

public class WebApp1ComplexFeature
{
    public string[] AllowedExtensions { get; set; } = null!;
    public int MaxUserCount { get; set; }
}