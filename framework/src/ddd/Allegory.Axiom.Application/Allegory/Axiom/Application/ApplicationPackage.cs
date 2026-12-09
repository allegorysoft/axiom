using System.Threading.Tasks;
using Allegory.Axiom.DependencyInjection;
using Allegory.Axiom.Hosting;
using Microsoft.Extensions.Hosting;

namespace Allegory.Axiom.Application;

internal sealed class ApplicationPackage : IConfigureApplication
{
    static ApplicationPackage()
    {
        AssemblyDependencyRegistrar.IgnoredServiceTypes.Add(typeof(IReadOnlyAppService));
    }

    public static Task ConfigureAsync(IHostApplicationBuilder builder)
    {
        return Task.CompletedTask;
    }
}