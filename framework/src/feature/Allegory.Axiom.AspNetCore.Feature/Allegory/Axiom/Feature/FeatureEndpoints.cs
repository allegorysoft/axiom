using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Allegory.Axiom.Feature;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Routing;

namespace Allegory.Axiom.Setting;

public static class FeatureEndpoints
{
    public static void MapFeatureEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes
            .MapGroup("/api/axiom/application/features")
            .WithTags("application", "features");

        group.MapGet("/", GetFeatureValuesAsync);
    }

    private static async ValueTask<Ok<Dictionary<string, JsonElement>>> GetFeatureValuesAsync(
        IFeatureDefinitionStore definitionStore)
    {
        var definitions = await definitionStore.GetListAsync();
        var values = definitions
            .Where(s => s.IsPublic && s.DefaultValue != null)
            .ToDictionary(x => x.Name, x => x.DefaultValue!.Value);

        //var result = await valueManager.FindAsync(definitions.Where(s => s.IsPublic));
        // var values = result
        //     .Where(x => x.Value != null)
        //     .ToDictionary(x => x.Key, x => x.Value!.Value);

        return TypedResults.Ok(values);
    }
}