using Allegory.Axiom.Data;

namespace Allegory.Axiom.Localization;

public static class LocalizationDefaults
{
    public static string TablePrefix { get; set; } = AxiomDbDefaults.TablePrefix;
    public static string? Schema { get; set; } = AxiomDbDefaults.Schema;
}