using System.Diagnostics;

namespace Allegory.Axiom.Permission;

public static class PermissionActivity
{
    public const string Name = "Allegory.Axiom.Permission";
    public static readonly ActivitySource Source = new(Name);
}