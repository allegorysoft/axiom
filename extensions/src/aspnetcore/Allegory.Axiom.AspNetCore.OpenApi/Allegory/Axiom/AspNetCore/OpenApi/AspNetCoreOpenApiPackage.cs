using System.Threading.Tasks;
using Allegory.Axiom.Hosting;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace Allegory.Axiom.AspNetCore.OpenApi;

internal sealed class AspNetCoreOpenApiPackage : IConfigureApplication
{
    public static Task ConfigureAsync(IHostApplicationBuilder builder)
    {
        builder.Services.TryAddEnumerable(
            ServiceDescriptor.Singleton<
                IPostConfigureOptions<OpenApiOptions>,
                ParentTagOpenApiConfiguration>());

        return Task.CompletedTask;
    }
}

internal sealed class ParentTagOpenApiConfiguration(
    ParentTagTransformer transformer) :
    IPostConfigureOptions<OpenApiOptions>
{
    public void PostConfigure(string? name, OpenApiOptions options)
    {
        options.AddDocumentTransformer(transformer);
    }
}