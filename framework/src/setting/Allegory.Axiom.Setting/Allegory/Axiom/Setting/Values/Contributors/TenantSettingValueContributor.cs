using System;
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

    public virtual ValueTask<SettingValue?> FindAsync(
        SettingDefinition definition,
        SettingValueIdentifier identifier)
    {
        if (identifier.Name == ISettingValueContributor.Tenant)
        {
            return Store.FindAsync(
                definition.Name,
                SettingValueIdentifier.Tenant(identifier.Key == null ? null : Guid.Parse(identifier.Key)));
        }

        // A user may belong to multiple tenants, so resolving a tenant-scoped setting
        // from a user identifier is ambiguous without an explicit tenant context.

        return ValueTask.FromResult<SettingValue?>(null);
    }

    public virtual ValueTask<ImmutableDictionary<string, SettingValue>> FindAsync(
        IReadOnlyCollection<SettingDefinition> definitions,
        SettingValueIdentifier identifier)
    {
        if (identifier.Name == ISettingValueContributor.Tenant)
        {
            return Store.FindAsync(
                definitions.Select(x => x.Name),
                SettingValueIdentifier.Tenant(identifier.Key == null ? null : Guid.Parse(identifier.Key)));
        }

        return ValueTask.FromResult(ImmutableDictionary<string, SettingValue>.Empty);
    }
}