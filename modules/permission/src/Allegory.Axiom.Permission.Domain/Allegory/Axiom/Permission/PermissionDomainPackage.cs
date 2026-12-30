using System.Threading.Tasks;
using Allegory.Axiom.Hosting;
using Allegory.Axiom.Permission.Domain.Definitions;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Allegory.Axiom.Permission.Domain;

internal sealed class PermissionDomainPackage : IConfigureApplication
{
    public static Task ConfigureAsync(IHostApplicationBuilder builder)
    {
        builder.AddBuilderAction<IHybridCacheBuilder>(c =>
        {
            c.AddSerializer<PermissionDefinitionCacheItem, PermissionDefinitionCacheSerializer>();
        });
        
        return Task.CompletedTask;
    }
}