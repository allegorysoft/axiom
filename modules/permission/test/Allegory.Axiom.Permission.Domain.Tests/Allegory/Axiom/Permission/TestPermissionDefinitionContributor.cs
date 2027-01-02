namespace Allegory.Axiom.Permission;

public class TestPermissionDefinitionContributor : IPermissionDefinitionContributor
{
    public const string Group1 = "TestGroup1";
    public const string Read = "Test.Read";
    public const string ReadChild = "Test.Read.Child";
    public const string Legacy = "Test.Legacy";
    
    public const string Group2 = "TestGroup2";
    public const string Write = "Test.Write";

    public void Contribute(PermissionDefinitionContext context)
    {
        var group = context.AddGroup(Group1);
        group.AddPermission(Read).AddChild(ReadChild);
        group.AddPermission(Legacy);

        context.AddGroup(Group2).AddPermission(Write);
    }
}