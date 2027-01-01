using Shouldly;
using Xunit;

namespace Allegory.Axiom.Permission;

public class PermissionDefinitionProviderTests(
    IntegrationTestFixture fixture) :
    SharedIntegrationTest(fixture)
{
    protected IPermissionDefinitionProvider Provider => Fixture.Service<IPermissionDefinitionProvider>();

    [Fact]
    public void ShouldGetDefinitions()
    {
        var group1 = Provider.Groups[TestContributor.Group1];
        group1.Permissions.Count.ShouldBe(2);
        var group2 = Provider.Groups[TestContributor.Group2];
        group2.Permissions.Count.ShouldBe(1);

        var read = Provider.Permissions[TestContributor.Read];
        read.Group.ShouldBeSameAs(group1);
        read.Parent.ShouldBeNull();
        read.Children.Count.ShouldBe(1);
        read.Children[0].Name.ShouldBe(TestContributor.ReadChild);
        read.IsEnabled.ShouldBeTrue();

        var readChild = Provider.Permissions[TestContributor.ReadChild];
        readChild.ShouldBeSameAs(read.Children[0]);
        readChild.Group.ShouldBeSameAs(group1);
        readChild.Parent.ShouldBeSameAs(read);
        readChild.Children.Count.ShouldBe(0);
    }

    [Fact]
    public void ShouldCallContributeThenPostContribute()
    {
        Provider.Permissions[TestContributor.Legacy].IsEnabled.ShouldBeFalse();
    }
}

file class TestContributor : IPermissionDefinitionContributor
{
    public const string Group1 = "TestGroup1";
    public const string Read = "Test.Read";
    public const string ReadChild = "Test.Read.Child";

    public const string Group2 = "TestGroup2";
    public const string Write = "Test.Write";

    public const string Legacy = "Test.Legacy";

    public void Contribute(PermissionDefinitionContext context)
    {
        var group = context.AddGroup(Group1);
        group.AddPermission(Read).AddChild(ReadChild);

        context.AddGroup(Group2).AddPermission(Write);

        group.AddPermission(Legacy);
    }
}

file class OverrideContributor : IPermissionDefinitionContributor
{
    public void Contribute(PermissionDefinitionContext context) { }

    public void PostContribute(PermissionDefinitionContext context)
    {
        context.FindPermission(TestContributor.Legacy)!.IsEnabled = false;
    }
}