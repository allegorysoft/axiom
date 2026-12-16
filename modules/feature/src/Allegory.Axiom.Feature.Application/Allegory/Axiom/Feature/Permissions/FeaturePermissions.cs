namespace Allegory.Axiom.Feature;

public static class FeaturePermissions
{
    public const string Group = "FeatureManagement";

    public static class Values
    {
        private const string Prefix = Group + ".Values";

        public const string Manage = Prefix + ".Manage";
        public const string ManageHost = Group + ".ManageHost";
    }
}