using System.Threading.Tasks;
using Allegory.Axiom.AspNetCore;
using Allegory.Axiom.Hosting;
using Allegory.Axiom.MultiTenancy;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;

internal sealed class WebApp2Package : IConfigureApplication, IInitializeApplication
{
    public static Task ConfigureAsync(IHostApplicationBuilder builder)
    {
        builder.AddAspNetCoreServiceDefaults();

        return Task.CompletedTask;
    }

    public static Task InitializeAsync(IHost host)
    {
        var app = host.GetWebApplication();

        app.MapDefaultEndpoints();

        app.UseRequestLocalization();
        app.UseExceptionHandler();
        app.UseAuthentication();
        app.UseMultiTenancy();
        app.UseAuthorization();

        return Task.CompletedTask;
    }
}
