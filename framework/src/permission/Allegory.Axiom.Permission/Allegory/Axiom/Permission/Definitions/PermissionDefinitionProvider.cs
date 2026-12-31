using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading;
using Allegory.Axiom.DependencyInjection;

namespace Allegory.Axiom.Permission;

public class PermissionDefinitionProvider : IPermissionDefinitionProvider, ISingletonService
{
    public PermissionDefinitionProvider(IEnumerable<IPermissionDefinitionContributor> contributors)
    {
        Contributors = contributors.ToImmutableList();
        LazyDefinitions = new Lazy<Definitions>(Initialize, LazyThreadSafetyMode.ExecutionAndPublication);
    }

    public FrozenDictionary<string, PermissionGroupDefinition> Groups => LazyDefinitions.Value.Groups;
    public FrozenDictionary<string, PermissionDefinition> Permissions => LazyDefinitions.Value.Permissions;

    protected ImmutableList<IPermissionDefinitionContributor> Contributors { get; }
    protected Lazy<Definitions> LazyDefinitions { get; }

    protected virtual Definitions Initialize()
    {
        var context = new PermissionDefinitionContext();

        foreach (var contributor in Contributors)
        {
            contributor.Contribute(context);
        }

        foreach (var contributor in Contributors)
        {
            contributor.PostContribute(context);
        }

        var groups = context.ToDefinition();
        var permissions = groups.Values
            .SelectMany(group => group.Permissions)
            .Flatten()
            .ToFrozenDictionary(permission => permission.Name);

        return new Definitions(groups, permissions);
    }

    protected sealed record Definitions(
        FrozenDictionary<string, PermissionGroupDefinition> Groups,
        FrozenDictionary<string, PermissionDefinition> Permissions);
}