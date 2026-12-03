using System.Threading.Tasks;
using Allegory.Axiom.EntityFrameworkCore;
using Allegory.Axiom.Hosting;
using Microsoft.Extensions.Hosting;

namespace Allegory.Axiom.Setting;

internal sealed class SettingEntityFrameworkCoreMongoDbPackage : IConfigureApplication
{
    static SettingEntityFrameworkCoreMongoDbPackage()
    {
        SettingDbContext.Contributors.Remove(SettingRelationalModelBuilderContributor.Instance);
        SettingDbContext.Contributors.Add(SettingMongoDbModelBuilderContributor.Instance);
    }

    public static Task ConfigureAsync(IHostApplicationBuilder builder)
    {
        builder.Services.UseMongoDbContextProvider<SettingDbContext>();

        return Task.CompletedTask;
    }
}