using System.Collections.Generic;

namespace Allegory.Axiom.Permission;

public static class PermissionDefinitionExtensions
{
    public static IEnumerable<PermissionDefinition> Flatten(
        this IEnumerable<PermissionDefinition> permissions)
    {
        foreach (var permission in permissions)
        {
            yield return permission;

            foreach (var child in permission.Children.Flatten())
            {
                yield return child;
            }
        }
    }

    public static IEnumerable<PermissionDefinitionBuilder> Flatten(
        this IEnumerable<PermissionDefinitionBuilder> permissions)
    {
        foreach (var permission in permissions)
        {
            yield return permission;

            foreach (var child in permission.Children.Flatten())
            {
                yield return child;
            }
        }
    }
}
