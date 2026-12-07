using System.Collections.Immutable;
using System.Threading.Tasks;
using Allegory.Axiom.DependencyInjection;

namespace Allegory.Axiom.Feature;

[Dependency(Strategy = RegistrationStrategy.TryAdd)]
public class InProcessFeatureDefinitionStore(
    IFeatureDefinitionProvider provider) :
    IFeatureDefinitionStore, ISingletonService
{
    protected IFeatureDefinitionProvider Provider { get; } = provider;

    public virtual ValueTask<ImmutableArray<FeatureDefinition>> GetListAsync()
    {
        return ValueTask.FromResult(Provider.Definitions.Values);
    }

    public virtual ValueTask<FeatureDefinition?> FindAsync(string name)
    {
        Provider.Definitions.TryGetValue(name, out var value);
        return ValueTask.FromResult(value);
    }
}