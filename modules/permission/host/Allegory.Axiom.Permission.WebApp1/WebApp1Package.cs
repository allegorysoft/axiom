using System.Threading.Tasks;
using Allegory.Axiom.AspNetCore;
using Allegory.Axiom.Hosting;
using Allegory.Axiom.MultiTenancy;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Scalar.AspNetCore;

internal sealed class WebApp1Package : IConfigureApplication, IInitializeApplication
{
    public static Task ConfigureAsync(IHostApplicationBuilder builder)
    {
        builder.Services.AddOpenApi();
        builder.AddAspNetCoreServiceDefaults();

        return Task.CompletedTask;
    }

    public static Task InitializeAsync(IHost host)
    {
        var app = host.GetWebApplication();

        if (app.Environment.IsDevelopment())
        {
            app.MapDefaultEndpoints();
            app.MapOpenApi();
            app.MapScalarApiReference("/");
        }

        app.UseRequestLocalization();
        app.UseExceptionHandler();
        app.UseAuthentication();
        app.UseMultiTenancy();
        app.UseAuthorization();

        return Task.CompletedTask;
    }
}
