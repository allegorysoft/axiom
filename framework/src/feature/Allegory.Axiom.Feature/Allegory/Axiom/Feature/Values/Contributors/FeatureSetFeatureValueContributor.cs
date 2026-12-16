using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;
using Allegory.Axiom.MultiTenancy;

namespace Allegory.Axiom.Feature;

public class FeatureSetFeatureValueContributor(
    IFeatureValueStore store,
    ITenantContextAccessor tenantContextAccessor) :
    IFeatureValueContributor
{
    public string Name => IFeatureValueContributor.FeatureSet;

    protected IFeatureValueStore Store { get; } = store;
    protected ITenantContextAccessor TenantContextAccessor { get; } = tenantContextAccessor;

    public virtual async ValueTask<FeatureValue?> FindAsync(FeatureDefinition definition)
    {
        var key = await GetKeyAsync(definition);

        if (!key.HasValue)
        {
            return null;
        }

        return await Store.FindAsync(
            definition.Name,
            FeatureValueIdentifier.FeatureSet(key.Value));
    }

    public virtual async ValueTask<ImmutableDictionary<string, FeatureValue>> FindAsync(
        IReadOnlyCollection<FeatureDefinition> definitions)
    {
        var key = await GetKeyAsync(definitions);

        if (!key.HasValue)
        {
            return ImmutableDictionary<string, FeatureValue>.Empty;
        }

        return await Store.FindAsync(
            definitions.Select(x => x.Name),
            FeatureValueIdentifier.FeatureSet(key.Value));
    }

    protected virtual ValueTask<Guid?> GetKeyAsync(params IReadOnlyCollection<FeatureDefinition> definition)
    {
        var tenant = TenantContextAccessor.Current?.Id;
        // var key = FeatureSetValueStore.Find(tenant); return key;
        return ValueTask.FromResult(TenantContextAccessor.Current?.Id);
    }

    public virtual async ValueTask<FeatureValue?> FindAsync(
        FeatureDefinition definition,
        FeatureValueIdentifier identifier)
    {
        if (identifier.Name == IFeatureValueContributor.Tenant)
        {
            // find feature set id
            // return
        }

        return null;
    }

    public virtual async ValueTask<ImmutableDictionary<string, FeatureValue>> FindAsync(
        IReadOnlyCollection<FeatureDefinition> definitions,
        FeatureValueIdentifier identifier)
    {
        if (identifier.Name == IFeatureValueContributor.Tenant)
        {
            // find feature set id
            // return
        }

        return ImmutableDictionary<string, FeatureValue>.Empty;
    }
}