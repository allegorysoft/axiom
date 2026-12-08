using System.Diagnostics;

namespace Allegory.Axiom.Localization;

public static class LocalizationActivity
{
    public const string Name = "Allegory.Axiom.Localization";
    public static readonly ActivitySource Source = new(Name);
}