namespace Allegory.Axiom.Feature;

public interface IFeatureDefinitionContributor
{
    void Contribute(FeatureDefinitionContext context);
    void PostContribute(FeatureDefinitionContext context) { }
}