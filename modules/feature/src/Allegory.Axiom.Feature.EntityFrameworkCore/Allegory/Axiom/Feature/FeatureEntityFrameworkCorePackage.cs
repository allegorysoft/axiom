using System.Threading.Tasks;
using Allegory.Axiom.EntityFrameworkCore;
using Allegory.Axiom.Hosting;
using Microsoft.Extensions.Hosting;

namespace Allegory.Axiom.Feature;

internal sealed class FeatureEntityFrameworkCorePackage : IConfigureApplication
{
    public static Task ConfigureAsync(IHostApplicationBuilder builder)
    {
        builder.Services.AddAxiomDbContext<FeatureDbContext>(o =>
        {
            o.AddRepository(typeof(EfCoreFeatureDefinitionRecordRepository<>));
            o.AddRepository(typeof(EfCoreFeatureValueRecordRepository<>));
            o.AddRepository(typeof(EfCoreFeatureSetRecordRepository<>));
            o.AddRepository(typeof(EfCoreFeatureSetAssignmentRecordRepository<>));
        });

        return Task.CompletedTask;
    }
}