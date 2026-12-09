using System.Threading.Tasks;
using Allegory.Axiom.EntityFrameworkCore;
using Allegory.Axiom.Hosting;
using Allegory.Axiom.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace Allegory.Axiom.Feature;

internal sealed class FeatureDomainTestsPackage : IConfigureApplication, IInitializeApplication
{
    public static Task ConfigureAsync(IHostApplicationBuilder builder)
    {
        builder.Services.ConfigureDbContext<FeatureDbContext>(b =>
        {
            b.UseSqlite($"Data Source={TestContext.Current.TestClass!.TestClassName + ".db"}");
        });

        return Task.CompletedTask;
    }

    public static async Task InitializeAsync(IHost host)
    {
        await MigrateAsync(host);
        await SynchronizeAsync(host);
    }

    private static async Task MigrateAsync(IHost host)
    {
        var manager = host.Services.GetRequiredService<IUnitOfWorkManager>();
        await using var uow = manager.Begin();

        var provider = host.Services.GetRequiredService<IDbContextProvider<FeatureDbContext>>();
        var dbContext = await provider.GetAsync();
        await dbContext.Database.EnsureDeletedAsync();
        await dbContext.Database.EnsureCreatedAsync();

        await uow.CompleteAsync();
    }

    private static async Task SynchronizeAsync(IHost host)
    {
        var manager = host.Services.GetRequiredService<IUnitOfWorkManager>();
        await using var uow = manager.Begin();

        var synchronizer = host.Services.GetRequiredService<FeatureDefinitionSynchronizer>();
        await synchronizer.SynchronizeAsync(cancellationToken: TestContext.Current.CancellationToken);

        await uow.CompleteAsync();
    }
}