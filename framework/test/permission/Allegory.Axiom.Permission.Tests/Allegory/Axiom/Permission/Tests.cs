using System;
using System.Buffers;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using Allegory.Axiom.Hosting;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Allegory.Axiom.Permission;

public class Tests(IntegrationTestFixture fixture) : SharedIntegrationTest(fixture)
{
    [Fact]
    public async Task Test()
    {
        var cache = Fixture.Service<HybridCache>();

        var group1 = new PermissionGroupDefinition("group1");
        var group1Permission1 = group1.AddPermission("Group1.Permission1");
        var group1Permission1Child1 = group1Permission1.AddChild("Group1.Permission1.Child1");
        var group1Permission2 = group1.AddPermission("Group1.Permission2");

        var group2 = new PermissionGroupDefinition("group2");
        var group2Permission1 = group2.AddPermission("Group2.Permission1");

        var groups = new Dictionary<string, PermissionGroupDefinition>
        {
            ["group1"] = group1,
            ["group2"] = group2
        };
        var permissions = new Dictionary<string, PermissionDefinition>()
        {
            ["Group1.Permission1"] = group1Permission1,
            ["Group1.Permission1.Child1"] = group1Permission1Child1,
            ["Group1.Permission2"] = group1Permission2,

            ["Group2.Permission1"] = group2Permission1,
        };
    }
}