using Allegory.Axiom.DependencyInjection;
using Allegory.Axiom.Permission;

namespace DefaultNamespace;

public class WebApp1PermissionDefinitionContributor : IPermissionDefinitionContributor, ISingletonService
{
    public void Contribute(PermissionDefinitionContext context)
    {
        var group = context.AddGroup("WebApp1");

        var read = group.AddPermission("WebApp1.Read");
        read.AddChild("WebApp1.Read.Child");

        group.AddPermission("WebApp1.Write");
        group.AddPermission("WebApp1.Legacy");
    }

    public void PostContribute(PermissionDefinitionContext context)
    {
        var permission = context.FindPermission("WebApp1.Legacy")!;
        permission.IsEnabled = false;
    }
}