using System.Collections.Generic;
using System.Collections.Immutable;
using System.Threading.Tasks;

namespace Allegory.Axiom.Feature;

internal sealed class DefaultFeatureValueContributor : IFeatureValueContributor
{
    public const string ContributorName = "D";

    public string Name => ContributorName;

    public ValueTask<FeatureValue?> FindAsync(FeatureDefinition definition)
    {
        return new ValueTask<FeatureValue?>(definition.DefaultValue);
    }

    public ValueTask<ImmutableDictionary<string, FeatureValue>> FindAsync(
        IReadOnlyCollection<FeatureDefinition> definitions)
    {
        var builder = ImmutableDictionary.CreateBuilder<string, FeatureValue>();

        foreach (var definition in definitions)
        {
            var value = definition.DefaultValue;
            if (value is not null)
            {
                builder.Add(definition.Name, value);
            }
        }

        return new ValueTask<ImmutableDictionary<string, FeatureValue>>(builder.ToImmutable());
    }

    public ValueTask<FeatureValue?> FindAsync(FeatureDefinition definition, FeatureValueIdentifier identifier)
    {
        return FindAsync(definition);
    }

    public ValueTask<ImmutableDictionary<string, FeatureValue>> FindAsync(
        IReadOnlyCollection<FeatureDefinition> definitions,
        FeatureValueIdentifier identifier)
    {
        return FindAsync(definitions);
    }
}