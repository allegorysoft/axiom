using System.Threading.Tasks;
using Allegory.Axiom.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Allegory.Axiom.Permission;

internal sealed class PermissionDomainPackage : IConfigureApplication
{
    public static Task ConfigureAsync(IHostApplicationBuilder builder)
    {
        if (PermissionDefaults.IsSynchronizationEnabled)
        {
            builder.Services.AddHostedService<PermissionDefinitionSynchronizerWorker>();
            builder.Services.AddSingleton<IPermissionDefinitionStore, PermissionDefinitionStore>();
        }

        return Task.CompletedTask;
    }
}