using System.Collections.Generic;
using Allegory.Axiom.MultiTenancy;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Permission;

public class PermissionDefinitionTests
{
    [Fact]
    public void ShouldCreateGroupDefinition()
    {
        var definition = new PermissionGroupDefinition(
            "TestGroup",
            displayName: KeyValuePair.Create("en", "Test Group"),
            policies: ["PolicyB", "PolicyA"]);

        definition.Name.ShouldBe("TestGroup");
        definition.DisplayName.ShouldNotBeNull();
        definition.DisplayName.Value.Key.ShouldBe("en");
        definition.DisplayName.Value.Value.ShouldBe("Test Group");
        definition.Policies.ShouldBe(["PolicyA", "PolicyB"]);
        definition.Permissions.ShouldBeEmpty();
    }

    [Fact]
    public void ShouldCreatePermissionDefinition()
    {
        var group = new PermissionGroupDefinition("TestGroup");
        var parent = new PermissionDefinition("Test", group);
        var definition = new PermissionDefinition(
            "Test.Read",
            group,
            parent,
            displayName: KeyValuePair.Create("en", "Read"),
            tenancySide: TenancySide.Tenant,
            policies: ["PolicyB", "PolicyA"],
            isEnabled: false);

        definition.Name.ShouldBe("Test.Read");
        definition.Group.ShouldBeSameAs(group);
        definition.Parent.ShouldBeSameAs(parent);
        definition.Children.ShouldBeEmpty();
        definition.DisplayName.ShouldNotBeNull();
        definition.DisplayName.Value.Key.ShouldBe("en");
        definition.DisplayName.Value.Value.ShouldBe("Read");
        definition.TenancySide.ShouldBe(TenancySide.Tenant);
        definition.Policies.ShouldBe(["PolicyA", "PolicyB"]);
        definition.IsEnabled.ShouldBeFalse();
    }

    [Fact]
    public void ShouldCreateDefinitionsFromBuilders()
    {
        var groupBuilder = new PermissionGroupDefinitionBuilder(
            "TestGroup",
            policies: ["PolicyB", "PolicyA"]);
        groupBuilder
            .AddPermission("Test.Read", policies: ["Docs.Read"], isEnabled: false)
            .AddChild("Test.Read.Child");

        var group = groupBuilder.ToDefinition();

        group.Name.ShouldBe("TestGroup");
        group.Policies.ShouldBe(["PolicyA", "PolicyB"]);

        var permission = group.Permissions[0];
        permission.Name.ShouldBe("Test.Read");
        permission.Group.ShouldBeSameAs(group);
        permission.Parent.ShouldBeNull();
        permission.TenancySide.ShouldBe(TenancySide.Hybrid);
        permission.Policies.ShouldBe(["Docs.Read"]);
        permission.IsEnabled.ShouldBeFalse();

        var child = permission.Children[0];
        child.Name.ShouldBe("Test.Read.Child");
        child.Group.ShouldBeSameAs(group);
        child.Parent.ShouldBeSameAs(permission);
        child.IsEnabled.ShouldBeTrue();
    }
}