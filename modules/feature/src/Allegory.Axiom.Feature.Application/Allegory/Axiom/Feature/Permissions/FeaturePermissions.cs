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

    public static class Set
    {
        public const string Default = Group + ".Set";
        public const string Create = Default + ".Create";
        public const string Update = Default + ".Update";
        public const string Delete = Default + ".Delete";
        public const string Assign = Default + ".Assign";
    }
}