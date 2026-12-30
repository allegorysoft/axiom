using System.Linq;
using System.Threading.Tasks;
using Allegory.Axiom.FileProvider;
using Allegory.Axiom.Hosting;
using Allegory.Axiom.Localization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace Allegory.Axiom.Setting;

internal sealed class SettingPackage : IConfigureApplication
{
    public static Task ConfigureAsync(IHostApplicationBuilder builder)
    {
        builder.Services.Configure<SettingOptions>(o =>
        {
            o.SettingValue.AddContributor<ConfigurationSettingValueContributor>();
            o.SettingValue.AddContributor<GlobalSettingValueContributor>();
            o.SettingValue.AddContributor<TenantSettingValueContributor>();
            o.SettingValue.AddContributor<UserSettingValueContributor>();
        });

        builder.Services.Configure<FileProviderOptions>(options => { options.AddEmbedded<SettingPackage>(); });

        builder.Services.Configure<LocalizationOptions>(options =>
        {
            options.Resources.Add<LocalizationResource>(
                defaultCulture: "en",
                paths: ["Allegory/Axiom/Setting/Localization/Resources"]);

            options.MapExceptionCode<LocalizationResource>(SettingExceptionCodes.Resource);
        });

        RegisterContributors(builder);

        return Task.CompletedTask;
    }

    private static void RegisterContributors(IHostApplicationBuilder builder)
    {
        var contributorType = typeof(ISettingDefinitionContributor);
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