using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Routing;

namespace Allegory.Axiom.AspNetCore;

public static class ApplicationEndpoints
{
    public static void MapApplicationEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes
            .MapGroup("/api/axiom/application")
            .WithTags("Application Configuration");

        group.MapGet("/", GetAsync);
    }

    private static async ValueTask<Ok<Dictionary<string, object>>> GetAsync(IApplicationEndpointManager manager)
    {
        var result = await manager.HandleAsync();
        return TypedResults.Ok(result);
    }
}