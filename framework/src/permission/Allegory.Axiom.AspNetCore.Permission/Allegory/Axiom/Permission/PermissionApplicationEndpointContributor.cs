using System.Threading.Tasks;
using Allegory.Axiom.AspNetCore;

namespace Allegory.Axiom.Permission;

public class PermissionApplicationEndpointContributor : IApplicationEndpointContributor
{
    public virtual Task ContributeAsync(ApplicationEndpointContext context)
    {
        return Task.CompletedTask;
    }
}