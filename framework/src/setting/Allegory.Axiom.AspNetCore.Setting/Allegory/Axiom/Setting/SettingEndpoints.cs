using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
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

        group.MapGet("/", GetSettingsAsync);
    }

    private static async ValueTask<IResult> GetSettingsAsync(
        ISettingDefinitionStore store,
        ISettingValueManager manager)
    {
        var definitions = await store.GetListAsync();
        var result = await manager.FindAsync(definitions.Where(s => s.IsPublic));

        var values = result
            .Where(x => x.Value != null)
            .ToDictionary(x => x.Key, x => x.Value!.Value);

        return Results.Ok(values);
    }
}