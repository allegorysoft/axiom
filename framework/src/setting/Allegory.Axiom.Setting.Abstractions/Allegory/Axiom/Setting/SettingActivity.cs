using System.Diagnostics;

namespace Allegory.Axiom.Setting;

public static class SettingActivity
{
    public const string Name = "Allegory.Axiom.Setting";
    public static readonly ActivitySource Source = new(Name);
}