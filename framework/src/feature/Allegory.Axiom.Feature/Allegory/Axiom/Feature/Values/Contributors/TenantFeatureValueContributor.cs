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
}