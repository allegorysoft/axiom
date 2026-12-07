using System;
using Allegory.Axiom.DependencyInjection;
using Allegory.Axiom.Feature;

namespace DefaultNamespace;

public class ConsoleAppFeatureDefinitionContributor : IFeatureDefinitionContributor, ISingletonService
{
    public void Contribute(FeatureDefinitionContext context)
    {
        context.Add(new FeatureDefinition("Private", FeatureValue.Create(1)));

        context.Add(FeatureDefinition.Create("Bool", true, isPublic: true));
        context.Add(FeatureDefinition.Create("String", "string-value", isPublic: true));
        context.Add(FeatureDefinition.Create("Datetime", DateTime.MinValue, isPublic: true));
        context.Add(FeatureDefinition.Create("Complex", new ConsoleAppComplexFeature
        {
            AllowedExtensions = ["pdf", "xml"],
            MaxUserCount = 1234
        }, isPublic: true));
    }
}

public class ConsoleAppComplexFeature
{
    public string[] AllowedExtensions { get; set; } = null!;
    public int MaxUserCount { get; set; }
}