using Allegory.Axiom.Data;

namespace Allegory.Axiom.Permission;

public static class PermissionDefaults
{
    public static bool IsSynchronizationEnabled { get; set; } = true;
    public static string TablePrefix { get; set; } = AxiomDbDefaults.TablePrefix;
    public static string? Schema { get; set; } = AxiomDbDefaults.Schema;
}