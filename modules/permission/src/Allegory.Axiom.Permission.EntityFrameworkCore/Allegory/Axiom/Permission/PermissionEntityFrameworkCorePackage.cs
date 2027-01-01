using System.Threading.Tasks;
using Allegory.Axiom.EntityFrameworkCore;
using Allegory.Axiom.Hosting;
using Microsoft.Extensions.Hosting;

namespace Allegory.Axiom.Permission;

internal sealed class PermissionEntityFrameworkCorePackage : IConfigureApplication
{
    public static Task ConfigureAsync(IHostApplicationBuilder builder)
    {
        builder.Services.AddAxiomDbContext<PermissionDbContext>(o =>
        {
            o.AddRepository(typeof(EfCorePermissionGroupDefinitionRecordRepository<>));
            o.AddRepository(typeof(EfCorePermissionDefinitionRecordRepository<>));
        });

        return Task.CompletedTask;
    }
}