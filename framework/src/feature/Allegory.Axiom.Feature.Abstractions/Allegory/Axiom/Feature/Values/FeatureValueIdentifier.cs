using System;

namespace Allegory.Axiom.Feature;

public readonly record struct FeatureValueIdentifier(string Name, string? Key)
{
    public static FeatureValueIdentifier Tenant(Guid? tenantId)
    {
        return new FeatureValueIdentifier(IFeatureValueContributor.Tenant, tenantId?.ToString("D"));
    }

    public static FeatureValueIdentifier FeatureSet(Guid featureSetId)
    {
        return new FeatureValueIdentifier(IFeatureValueContributor.FeatureSet, featureSetId.ToString("D"));
    }

    public bool IsHostSide()
    {
        return Name == IFeatureValueContributor.Tenant && Key == null;
    }
}