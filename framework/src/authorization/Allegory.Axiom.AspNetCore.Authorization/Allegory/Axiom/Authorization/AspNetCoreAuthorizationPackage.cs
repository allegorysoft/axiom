using System.Threading.Tasks;
using Allegory.Axiom.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Allegory.Axiom.Authorization;

internal sealed class AspNetCoreAuthorizationPackage : IConfigureApplication
{
    public static Task ConfigureAsync(IHostApplicationBuilder builder)
    {
        var authorizationBuilder = builder.Services.AddAuthorizationBuilder();
        builder.AddBuilder(authorizationBuilder);

        return Task.CompletedTask;
    }
}