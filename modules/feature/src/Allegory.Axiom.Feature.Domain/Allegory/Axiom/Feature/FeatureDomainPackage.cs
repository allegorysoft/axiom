using System.Threading.Tasks;
using Allegory.Axiom.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Allegory.Axiom.Feature;

internal sealed class FeatureDomainPackage : IConfigureApplication
{
    public static Task ConfigureAsync(IHostApplicationBuilder builder)
    {
        if (FeatureDefaults.IsSynchronizationEnabled)
        {
            builder.Services.AddHostedService<FeatureDefinitionSynchronizerWorker>();
            builder.Services.AddSingleton<IFeatureDefinitionStore, FeatureDefinitionStore>();
        }

        return Task.CompletedTask;
    }
}