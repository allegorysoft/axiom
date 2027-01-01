using System.Linq;
using System.Threading.Tasks;
using Allegory.Axiom.AspNetCore;
using Allegory.Axiom.DependencyInjection;

namespace Allegory.Axiom.Permission;

public class PermissionApplicationEndpointContributor(
    IPermissionDefinitionStore definitionStore) :
    IApplicationEndpointContributor, ISingletonService
{
    protected IPermissionDefinitionStore DefinitionStore { get; } = definitionStore;

    public virtual async Task ContributeAsync(ApplicationEndpointContext context)
    {
        var permissions = await DefinitionStore.GetPermissionListAsync();

        context.Properties["permissions"] = permissions.Select(p => p.Name).ToArray();
    }
}