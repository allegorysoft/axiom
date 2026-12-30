using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Threading;
using Allegory.Axiom.DependencyInjection;

namespace Allegory.Axiom.Permission;

public class PermissionDefinitionProvider : IPermissionDefinitionProvider, ISingletonService
{
    public PermissionDefinitionProvider(IEnumerable<IPermissionDefinitionContributor> contributors)
    {
        Contributors = contributors.ToImmutableList();

        LazySettings = new Lazy<FrozenDictionary<string, PermissionGroupDefinition>>(
            Initialize,
            LazyThreadSafetyMode.ExecutionAndPublication);
    }

    public FrozenDictionary<string, PermissionGroupDefinition> Groups => LazySettings.Value;

    protected ImmutableList<IPermissionDefinitionContributor> Contributors { get; }
    protected Lazy<FrozenDictionary<string, PermissionGroupDefinition>> LazySettings { get; }

    protected virtual FrozenDictionary<string, PermissionGroupDefinition> Initialize()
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

        return context.Groups.ToFrozenDictionary();
    }
}