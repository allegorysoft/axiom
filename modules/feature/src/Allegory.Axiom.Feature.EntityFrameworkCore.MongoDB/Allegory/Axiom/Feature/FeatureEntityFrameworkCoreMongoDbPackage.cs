using System.Threading.Tasks;
using Allegory.Axiom.EntityFrameworkCore;
using Allegory.Axiom.Hosting;
using Microsoft.Extensions.Hosting;

namespace Allegory.Axiom.Feature;

internal sealed class FeatureEntityFrameworkCoreMongoDbPackage : IConfigureApplication
{
    static FeatureEntityFrameworkCoreMongoDbPackage()
    {
        FeatureDbContext.Contributors.Remove(FeatureRelationalModelBuilderContributor.Instance);
        FeatureDbContext.Contributors.Add(FeatureMongoDbModelBuilderContributor.Instance);
    }

    public static Task ConfigureAsync(IHostApplicationBuilder builder)
    {
        builder.Services.UseMongoDbContextProvider<FeatureDbContext>();

        return Task.CompletedTask;
    }
}
