using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;
using Allegory.Axiom.MultiTenancy;

namespace Allegory.Axiom.Feature;

public class TenantFeatureValueContributor(
    IFeatureValueStore store,
    ITenantContextAccessor tenantContextAccessor) :
    IFeatureValueContributor
{
    public string Name => IFeatureValueContributor.Tenant;

    protected IFeatureValueStore Store { get; } = store;
    protected ITenantContextAccessor TenantContextAccessor { get; } = tenantContextAccessor;

    public virtual ValueTask<FeatureValue?> FindAsync(FeatureDefinition definition)
    {
        return Store.FindAsync(
            definition.Name,
            FeatureValueIdentifier.Tenant(TenantContextAccessor.Current?.Id));
    }

    public virtual ValueTask<ImmutableDictionary<string, FeatureValue>> FindAsync(
        IReadOnlyCollection<FeatureDefinition> definitions)
    {
        return Store.FindAsync(
            definitions.Select(x => x.Name),
            FeatureValueIdentifier.Tenant(TenantContextAccessor.Current?.Id));
    }

    public virtual ValueTask<FeatureValue?> FindAsync(
        FeatureDefinition definition,
        FeatureValueIdentifier identifier)
    {
        if (identifier.Name == IFeatureValueContributor.Tenant)
        {
            return Store.FindAsync(
                definition.Name,
                FeatureValueIdentifier.Tenant(identifier.Key == null ? null : Guid.Parse(identifier.Key)));
        }

        // A tenant-scoped feature cannot be resolved from a higher-level contributor
        // without an explicit tenant identifier.

        return ValueTask.FromResult<FeatureValue?>(null);
    }

    public virtual ValueTask<ImmutableDictionary<string, FeatureValue>> FindAsync(
        IReadOnlyCollection<FeatureDefinition> definitions,
        FeatureValueIdentifier identifier)
    {
        if (identifier.Name == IFeatureValueContributor.Tenant)
        {
            return Store.FindAsync(
                definitions.Select(x => x.Name),
                FeatureValueIdentifier.Tenant(identifier.Key == null ? null : Guid.Parse(identifier.Key)));
        }

        return ValueTask.FromResult(ImmutableDictionary<string, FeatureValue>.Empty);
    }
}