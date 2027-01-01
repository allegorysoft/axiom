using System.Threading.Tasks;
using Allegory.Axiom.AspNetCore;
using Allegory.Axiom.Hosting;
using Microsoft.Extensions.Hosting;

namespace Allegory.Axiom.Permission;

internal sealed class AspNetCorePermissionPackage : IInitializeApplication
{
    public static Task InitializeAsync(IHost host)
    {
        host.GetDefaultRouteGroupBuilder().MapPermissionEndpoints();

        return Task.CompletedTask;
    }
}