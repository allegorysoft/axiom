using System.Threading.Tasks;
using Allegory.Axiom.EntityFrameworkCore;
using Allegory.Axiom.Hosting;
using Microsoft.Extensions.Hosting;

namespace Allegory.Axiom.Permission;

internal sealed class PermissionEntityFrameworkCoreMongoDbPackage : IConfigureApplication
{
    static PermissionEntityFrameworkCoreMongoDbPackage()
    {
        PermissionDbContext.Contributors.Remove(PermissionRelationalModelBuilderContributor.Instance);
        PermissionDbContext.Contributors.Add(PermissionMongoDbModelBuilderContributor.Instance);
    }

    public static Task ConfigureAsync(IHostApplicationBuilder builder)
    {
        builder.Services.UseMongoDbContextProvider<PermissionDbContext>();

        return Task.CompletedTask;
    }
}
