using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;
using Allegory.Axiom.MultiTenancy;

namespace Allegory.Axiom.Feature;

public class FeatureSetFeatureValueContributor(
    IFeatureValueStore featureValueStore,
    ITenantContextAccessor tenantContextAccessor,
    IFeatureSetStore featureSetStore,
    TimeProvider timeProvider) :
    IFeatureValueContributor
{
    public string Name => IFeatureValueContributor.FeatureSet;

    protected IFeatureValueStore FeatureValueStore { get; } = featureValueStore;
    protected ITenantContextAccessor TenantContextAccessor { get; } = tenantContextAccessor;
    protected IFeatureSetStore FeatureSetStore { get; } = featureSetStore;
    protected TimeProvider TimeProvider { get; } = timeProvider;

    public virtual async ValueTask<FeatureValue?> FindAsync(FeatureDefinition definition)
    {
        var featureSetId = await GetKeyAsync(TenantContextAccessor.Current?.Id);

        if (!featureSetId.HasValue)
        {
            return null;
        }

        return await FeatureValueStore.FindAsync(
            definition.Name,
            FeatureValueIdentifier.FeatureSet(featureSetId.Value));
    }

    public virtual async ValueTask<ImmutableDictionary<string, FeatureValue>> FindAsync(
        IReadOnlyCollection<FeatureDefinition> definitions)
    {
        var featureSetId = await GetKeyAsync(TenantContextAccessor.Current?.Id);

        if (!featureSetId.HasValue)
        {
            return ImmutableDictionary<string, FeatureValue>.Empty;
        }

        return await FeatureValueStore.FindAsync(
            definitions.Select(x => x.Name),
            FeatureValueIdentifier.FeatureSet(featureSetId.Value));
    }

    public virtual async ValueTask<FeatureValue?> FindAsync(
        FeatureDefinition definition,
        FeatureValueIdentifier identifier)
    {
        switch (identifier.Name)
        {
            case IFeatureValueContributor.FeatureSet:
                return await FeatureValueStore.FindAsync(
                    definition.Name,
                    FeatureValueIdentifier.FeatureSet(Guid.Parse(identifier.Key!)));

            case IFeatureValueContributor.Tenant when Guid.TryParse(identifier.Key, out var tenantId):
            {
                var featureSetId = await GetKeyAsync(tenantId);

                if (!featureSetId.HasValue)
                {
                    break;
                }

                return await FeatureValueStore.FindAsync(
                    definition.Name,
                    FeatureValueIdentifier.FeatureSet(featureSetId.Value));
            }
        }

        return null;
    }

    public virtual async ValueTask<ImmutableDictionary<string, FeatureValue>> FindAsync(
        IReadOnlyCollection<FeatureDefinition> definitions,
        FeatureValueIdentifier identifier)
    {
        switch (identifier.Name)
        {
            case IFeatureValueContributor.FeatureSet:
                return await FeatureValueStore.FindAsync(
                    definitions.Select(x => x.Name),
                    FeatureValueIdentifier.FeatureSet(Guid.Parse(identifier.Key!)));

            case IFeatureValueContributor.Tenant when Guid.TryParse(identifier.Key, out var tenantId):
            {
                var featureSetId = await GetKeyAsync(tenantId);

                if (!featureSetId.HasValue)
                {
                    break;
                }

                return await FeatureValueStore.FindAsync(
                    definitions.Select(x => x.Name),
                    FeatureValueIdentifier.FeatureSet(featureSetId.Value));
            }
        }

        return ImmutableDictionary<string, FeatureValue>.Empty;
    }

    protected virtual async ValueTask<Guid?> GetKeyAsync(Guid? tenantId)
    {
        if (!tenantId.HasValue)
        {
            return null;
        }

        var assignment = await FeatureSetStore.FindAssignmentAsync(tenantId.Value);
        if (assignment == null)
        {
            return null;
        }

        var date = TimeProvider.GetUtcNow().UtcDateTime;
        if (assignment.Start > date || assignment.End <= date)
        {
            return null;
        }

        return assignment.FeatureSetId;
    }
}