namespace Allegory.Axiom.Feature;

public static class FeatureExceptionCodes
{
    public const string Resource = "Axiom.Feature";

    public const string DefinitionNotFound = $"{Resource}:DefinitionNotFound";
    public const string ValueNotFound = $"{Resource}:ValueNotFound";
    public const string ContributorDoesNotSupportUpdates = $"{Resource}:ContributorDoesNotSupportUpdates";
    public const string SetAlreadyExists = $"{Resource}:SetAlreadyExists";
}