using Allegory.Axiom.DependencyInjection;
using Allegory.Axiom.Permission;

namespace DefaultNamespace;

public class WebApp2PermissionDefinitionContributor : IPermissionDefinitionContributor, ISingletonService
{
    public void Contribute(PermissionDefinitionContext context)
    {
        var group = context.AddGroup("WebApp2");

        var read = group.AddPermission("WebApp2.Read");
        read.AddChild("WebApp2.Read.Child");

        group.AddPermission("WebApp2.Write");
    }
}
