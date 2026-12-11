using System.Threading.Tasks;
using Allegory.Axiom.FileProvider;
using Allegory.Axiom.Hosting;
using Allegory.Axiom.Localization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Allegory.Axiom.Feature;

internal sealed class FeaturePackage : IConfigureApplication
{
    public static Task ConfigureAsync(IHostApplicationBuilder builder)
    {
        builder.Services.Configure<FeatureOptions>(o =>
        {
            o.FeatureValue.AddContributor<ConfigurationFeatureValueContributor>();
            //o.FeatureValue.AddContributor<FeatureSetFeatureValueContributor>();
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

        return Task.CompletedTask;
    }
}