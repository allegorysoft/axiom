using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;
using Allegory.Axiom.MultiTenancy;

namespace Allegory.Axiom.Setting;

public class TenantSettingValueContributor(
    ISettingValueStore store,
    ITenantContextAccessor tenantContextAccessor) :
    ISettingValueContributor
{
    public string Name => ISettingValueContributor.Tenant;
    protected ISettingValueStore Store { get; } = store;
    protected ITenantContextAccessor TenantContextAccessor { get; } = tenantContextAccessor;

    public virtual ValueTask<SettingValue?> FindAsync(SettingDefinition definition)
    {
        return Store.FindAsync(
            definition.Name,
            SettingValueIdentifier.Tenant(TenantContextAccessor.Current?.Id));
    }

    public virtual ValueTask<ImmutableDictionary<string, SettingValue>> FindAsync(
        IReadOnlyCollection<SettingDefinition> definitions)
    {
        return Store.FindAsync(
            definitions.Select(x => x.Name),
            SettingValueIdentifier.Tenant(TenantContextAccessor.Current?.Id));
    }
}