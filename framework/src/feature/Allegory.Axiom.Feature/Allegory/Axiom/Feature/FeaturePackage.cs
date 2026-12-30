using System.Linq;
using System.Threading.Tasks;
using Allegory.Axiom.FileProvider;
using Allegory.Axiom.Hosting;
using Allegory.Axiom.Localization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace Allegory.Axiom.Feature;

internal sealed class FeaturePackage : IConfigureApplication
{
    public static Task ConfigureAsync(IHostApplicationBuilder builder)
    {
        builder.Services.Configure<FeatureOptions>(o =>
        {
            o.FeatureValue.AddContributor<FeatureSetFeatureValueContributor>();
            o.FeatureValue.AddContributor<TenantFeatureValueContributor>();
        });

        builder.Services.Configure<FileProviderOptions>(options => { options.AddEmbedded<FeaturePackage>(); });

        builder.Services.Configure<LocalizationOptions>(options =>
        {
            options.Resources.Add<LocalizationResource>(
                defaultCulture: "en",
                paths: ["Allegory/Axiom/Feature/Localization/Resources"]);

            options.MapExceptionCode<LocalizationResource>(FeatureExceptionCodes.Resource);
        });

        RegisterContributors(builder);

        return Task.CompletedTask;
    }

    private static void RegisterContributors(IHostApplicationBuilder builder)
    {
        var contributorType = typeof(IFeatureDefinitionContributor);
        var targetAssembly = contributorType.Assembly;

        var assemblies = builder
            .GetAxiomApplication().Assemblies
            .Where(a => a
                .GetReferencedAssemblies()
                .Any(r => r.FullName == targetAssembly.FullName) || a == targetAssembly);

        var contributors = assemblies
            .SelectMany(a => a.GetTypes())
            .Where(t => t is {IsClass: true, IsAbstract: false} && contributorType.IsAssignableFrom(t));

        foreach (var contributor in contributors)
        {
            builder.Services.TryAddEnumerable(ServiceDescriptor.Singleton(contributorType, contributor));
        }
    }
}