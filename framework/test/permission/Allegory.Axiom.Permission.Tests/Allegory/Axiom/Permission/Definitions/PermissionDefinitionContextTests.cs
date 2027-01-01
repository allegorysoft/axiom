using System;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Permission;

public class PermissionDefinitionContextTests
{
    [Fact]
    public void ShouldAddGroup()
    {
        var context = new PermissionDefinitionContext();

        var group = context.AddGroup("TestGroup");

        context.Groups["TestGroup"].ShouldBeSameAs(group);
    }

    [Fact]
    public void ShouldThrowWhenAddingDuplicateGroup()
    {
        var context = new PermissionDefinitionContext();
        context.AddGroup("TestGroup");

        Should.Throw<ArgumentException>(() => context.AddGroup("TestGroup"));
    }

    [Fact]
    public void ShouldFindPermission()
    {
        var context = new PermissionDefinitionContext();
        var permission = context.AddGroup("Group1").AddPermission("Test.Read");
        var child = permission.AddChild("Test.Read.Child");
        var grandchild = child.AddChild("Test.Read.Child.Grandchild");
        var other = context.AddGroup("Group2").AddPermission("Test.Write");

        context.FindPermission("Test.Read").ShouldBeSameAs(permission);
        context.FindPermission("Test.Read.Child").ShouldBeSameAs(child);
        context.FindPermission("Test.Read.Child.Grandchild").ShouldBeSameAs(grandchild);
        context.FindPermission("Test.Write").ShouldBeSameAs(other);
        context.FindPermission("Missing").ShouldBeNull();
    }

    [Fact]
    public void ShouldConvertToDefinitionsWithRelations()
    {
        var context = new PermissionDefinitionContext();
        context.AddGroup("Group1")
            .AddPermission("Test.Read")
            .AddChild("Test.Read.Child")
            .AddChild("Test.Read.Child.Grandchild");
        context.AddGroup("Group2").AddPermission("Test.Write");

        var definitions = context.ToDefinition();

        definitions.Count.ShouldBe(2);

        var group1 = definitions["Group1"];
        var group2 = definitions["Group2"];

        var permission = group1.Permissions[0];
        permission.Name.ShouldBe("Test.Read");
        permission.Group.ShouldBeSameAs(group1);
        permission.Parent.ShouldBeNull();

        var child = permission.Children[0];
        child.Name.ShouldBe("Test.Read.Child");
        child.Group.ShouldBeSameAs(group1);
        child.Parent.ShouldBeSameAs(permission);

        var grandchild = child.Children[0];
        grandchild.Name.ShouldBe("Test.Read.Child.Grandchild");
        grandchild.Group.ShouldBeSameAs(group1);
        grandchild.Parent.ShouldBeSameAs(child);
        grandchild.Children.ShouldBeEmpty();

        var other = group2.Permissions[0];
        other.Name.ShouldBe("Test.Write");
        other.Group.ShouldBeSameAs(group2);
        other.Parent.ShouldBeNull();
    }

    // Duplicate permission name

    [Fact]
    public void ShouldThrowOnDuplicatePermissionAcrossGroups()
    {
        var context = new PermissionDefinitionContext();
        context.AddGroup("Group1").AddPermission("Test.Read");
        context.AddGroup("Group2").AddPermission("Test.Read");

        var exception = Should.Throw<InvalidOperationException>(context.ToDefinition);
    }

    [Fact]
    public void ShouldThrowOnDuplicatePermissionWithinSameGroup()
    {
        var context = new PermissionDefinitionContext();
        var group = context.AddGroup("TestGroup");
        group.AddPermission("Test.Read");
        group.AddPermission("Test.Read");

        var exception = Should.Throw<InvalidOperationException>(context.ToDefinition);
    }

    [Fact]
    public void ShouldThrowOnDuplicateNestedPermissionName()
    {
        var context = new PermissionDefinitionContext();
        context.AddGroup("Group1").AddPermission("Test.Read");
        context.AddGroup("Group2").AddPermission("Test.Write").AddChild("Test.Read");

        var exception = Should.Throw<InvalidOperationException>(context.ToDefinition);
    }

    // Move

    [Fact]
    public void ShouldMoveRootPermissionToExistingGroup()
    {
        var context = new PermissionDefinitionContext();
        var source = context.AddGroup("Group1");
        var target = context.AddGroup("Group2");
        var permission = source.AddPermission("Test.Read");
        var child = permission.AddChild("Test.Read.Child");
        target.AddPermission("Test.Write");

        var moved = context.MovePermission("Test.Read", "Group2");

        moved.ShouldBeSameAs(permission);
        source.Permissions.ShouldBeEmpty();
        target.Permissions.Count.ShouldBe(2);
        target.Permissions[0].Name.ShouldBe("Test.Write");
        target.Permissions[1].ShouldBeSameAs(permission);
        permission.Children[0].ShouldBeSameAs(child);

        var definitions = context.ToDefinition();
        definitions["Group1"].Permissions.ShouldBeEmpty();
        definitions["Group2"].Permissions[1].Name.ShouldBe("Test.Read");
        definitions["Group2"].Permissions[1].Group.ShouldBeSameAs(definitions["Group2"]);
    }

    [Fact]
    public void ShouldMoveRootPermissionToNewGroup()
    {
        var context = new PermissionDefinitionContext();
        var source = context.AddGroup("Group1");
        var permission = source.AddPermission("Test.Read");

        var moved = context.MovePermission("Test.Read", "Group2");

        moved.ShouldBeSameAs(permission);
        source.Permissions.ShouldBeEmpty();
        context.Groups.Count.ShouldBe(2);
        context.Groups["Group2"].Permissions.Count.ShouldBe(1);
        context.Groups["Group2"].Permissions[0].ShouldBeSameAs(permission);
    }

    [Fact]
    public void ShouldReturnSamePermissionWhenMovingWithinSameGroup()
    {
        var context = new PermissionDefinitionContext();
        var group = context.AddGroup("TestGroup");
        var permission = group.AddPermission("Test.Read");
        group.AddPermission("Test.Write");

        var moved = context.MovePermission("Test.Read", "TestGroup");

        moved.ShouldBeSameAs(permission);
        group.Permissions.Count.ShouldBe(2);
        group.Permissions[0].ShouldBeSameAs(permission);
        group.Permissions[1].Name.ShouldBe("Test.Write");
    }

    [Fact]
    public void ShouldThrowWhenMovingMissingPermission()
    {
        var context = new PermissionDefinitionContext();
        context.AddGroup("TestGroup").AddPermission("Test.Read");

        var exception = Should.Throw<InvalidOperationException>(() => context.MovePermission("Missing", "TestGroup"));
    }

    [Fact]
    public void ShouldThrowWhenMovingNestedPermission()
    {
        var context = new PermissionDefinitionContext();
        context.AddGroup("Group1")
            .AddPermission("Test.Read")
            .AddChild("Test.Read.Child");
        context.AddGroup("Group2");

        var childException =
            Should.Throw<InvalidOperationException>(() => context.MovePermission("Test.Read.Child", "Group2"));

        context.Groups["Group1"].Permissions.Count.ShouldBe(1);
        context.Groups["Group2"].Permissions.ShouldBeEmpty();
    }
}