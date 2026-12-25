using System.Threading.Tasks;
using Allegory.Axiom.Feature;
using Microsoft.AspNetCore.Authorization;

namespace Allegory.Axiom.Authorization;

public class FeatureAuthorizationHandler(
    IFeatureValueManager manager) :
    AuthorizationHandler<FeatureAuthorizationRequirement>
{
    protected IFeatureValueManager Manager { get; } = manager;

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        FeatureAuthorizationRequirement requirement)
    {
        var isEnabled = await Manager.FindAsync<bool>(requirement.Name);

        if (isEnabled)
        {
            context.Succeed(requirement);
        }
    }
}