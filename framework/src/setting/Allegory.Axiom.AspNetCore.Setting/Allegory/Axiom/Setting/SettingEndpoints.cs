using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Routing;

namespace Allegory.Axiom.Setting;

public static class SettingEndpoints
{
    public static void MapSettingEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes
            .MapGroup("/api/axiom/application/settings")
            .WithTags("application", "settings");

        // AddApplicationContributor("settings", GetSettings)

        group.MapGet("/", GetSettingValuesAsync);
    }

    private static async ValueTask<Ok<Dictionary<string, JsonElement>>> GetSettingValuesAsync(
        ISettingDefinitionStore definitionStore,
        ISettingValueManager valueManager)
    {
        var definitions = await definitionStore.GetListAsync();
        var result = await valueManager.FindAsync(definitions.Where(s => s.IsPublic));

        var values = result
            .Where(x => x.Value != null)
            .ToDictionary(x => x.Key, x => x.Value!.Value);

        return TypedResults.Ok(values);
    }
}