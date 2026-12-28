using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace Allegory.Axiom.Authorization;

public class PermissionAuthorizationHandler : AuthorizationHandler<PermissionAuthorizationRequirement>
{
    //protected IPermissionValueManager Manager { get; } = manager;

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionAuthorizationRequirement requirement)
    {
        if (context.User.Identity?.IsAuthenticated != true)
        {
            return;
        }

        // var isEnabled = await Manager.IsGrantedAsync(requirement.Name);
        //
        // if (isEnabled)
        // {
        //     context.Succeed(requirement);
        // }
    }
}