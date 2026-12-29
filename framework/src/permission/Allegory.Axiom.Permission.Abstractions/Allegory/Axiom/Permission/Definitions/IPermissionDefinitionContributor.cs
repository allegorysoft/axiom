namespace Allegory.Axiom.Permission;

public interface IPermissionDefinitionContributor
{
    void Contribute(PermissionDefinitionContext context);
    void PostContribute(PermissionDefinitionContext context) { }
}
