using Allegory.Axiom.Permission;

namespace DefaultNamespace;

public class ConsoleAppPermissionDefinitionContributor : IPermissionDefinitionContributor
{
    public void Contribute(PermissionDefinitionContext context)
    {
        var group = context.AddGroup("ConsoleApp");

        var read = group.AddPermission("ConsoleApp.Read");
        read.AddChild("ConsoleApp.Read.Child");

        group.AddPermission("ConsoleApp.Write");
    }
}
