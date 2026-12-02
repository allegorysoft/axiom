using System;

namespace Allegory.Axiom.Setting;

public readonly record struct SettingValueIdentifier(string Name, string? Key)
{
    public static SettingValueIdentifier Global { get; } = new(ISettingValueContributor.Global, null);

    public static SettingValueIdentifier Tenant(Guid? tenantId)
    {
        return new SettingValueIdentifier(ISettingValueContributor.Tenant, tenantId?.ToString("D"));
    }

    public static SettingValueIdentifier User(string userId)
    {
        return new SettingValueIdentifier(ISettingValueContributor.User, userId);
    }
}