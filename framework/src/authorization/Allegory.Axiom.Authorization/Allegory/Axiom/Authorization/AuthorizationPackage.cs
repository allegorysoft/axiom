using System.Threading.Tasks;
using Allegory.Axiom.Hosting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Allegory.Axiom.Authorization;

internal sealed class AuthorizationPackage : IConfigureApplication
{
    public static Task ConfigureAsync(IHostApplicationBuilder builder)
    {
        builder.Services.AddAuthorizationCore();

        builder.Services.AddSingleton<IAuthorizationPolicyProvider, AxiomAuthorizationPolicyProvider>();

        builder.Services.AddSingleton<IAuthorizationHandler, FeatureAuthorizationHandler>();
        builder.Services.AddSingleton<IAuthorizationHandler, PermissionAuthorizationHandler>();

        return Task.CompletedTask;
    }
}