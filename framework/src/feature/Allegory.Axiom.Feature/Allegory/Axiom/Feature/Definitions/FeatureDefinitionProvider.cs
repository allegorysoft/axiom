using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Threading;
using Allegory.Axiom.DependencyInjection;

namespace Allegory.Axiom.Feature;

public class FeatureDefinitionProvider : IFeatureDefinitionProvider, ISingletonService
{
    public FeatureDefinitionProvider(IEnumerable<IFeatureDefinitionContributor> contributors)
    {
        Contributors = contributors.ToImmutableList();

        LazySettings = new Lazy<FrozenDictionary<string, FeatureDefinition>>(
            Initialize,
            LazyThreadSafetyMode.ExecutionAndPublication);
    }

    public FrozenDictionary<string, FeatureDefinition> Definitions => LazySettings.Value;

    protected ImmutableList<IFeatureDefinitionContributor> Contributors { get; }
    protected Lazy<FrozenDictionary<string, FeatureDefinition>> LazySettings { get; }

    protected virtual FrozenDictionary<string, FeatureDefinition> Initialize()
    {
        var context = new FeatureDefinitionContext();

        foreach (var contributor in Contributors)
        {
            contributor.Contribute(context);
        }

        foreach (var contributor in Contributors)
        {
            contributor.PostContribute(context);
        }

        return context.Definitions.ToFrozenDictionary();
    }
}