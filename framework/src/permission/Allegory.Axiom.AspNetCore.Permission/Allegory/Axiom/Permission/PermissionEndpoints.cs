using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Routing;

namespace Allegory.Axiom.Permission;

public static class PermissionEndpoints
{
    public static void MapPermissionEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes
            .MapGroup("/api/axiom/application/permissions")
            .WithTags("Application Configuration");

        group.MapGet("/", GetPermissionDefinitionsAsync);
    }

    private static async ValueTask<Ok<string[]>> GetPermissionDefinitionsAsync(
        IPermissionDefinitionStore definitionStore)
    {
        var permissions = await definitionStore.GetPermissionListAsync();

        return TypedResults.Ok(permissions.Select(permission => permission.Name).ToArray());
    }
}