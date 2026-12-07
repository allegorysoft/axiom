using System.Threading.Tasks;
using Allegory.Axiom.Hosting;
using Allegory.Axiom.Setting;
using Microsoft.Extensions.Hosting;

namespace Allegory.Axiom.AspNetCore.Feature;

public class AspNetCoreFeaturePackage : IInitializeApplication
{
    public static Task InitializeAsync(IHost host)
    {
        host.GetDefaultRouteGroupBuilder().MapFeatureEndpoints();

        return Task.CompletedTask;
    }
}