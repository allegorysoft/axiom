using Allegory.Axiom.DependencyInjection;

namespace Allegory.Axiom.Feature;

public class TestFeatureDefinitionContributor : IFeatureDefinitionContributor, ISingletonService
{
    public const string Feature1 = "Feature1";
    public const string Feature2 = "Feature2";
    public const string Feature3 = "Feature3";

    public void Contribute(FeatureDefinitionContext context)
    {
        context.Add(new FeatureDefinition(Feature1, isPublic: true));
        context.Add(new FeatureDefinition(Feature2));
        context.Add(new FeatureDefinition(Feature3));
    }
}