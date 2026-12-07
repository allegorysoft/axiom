using System.Collections.Immutable;
using System.Threading.Tasks;

namespace Allegory.Axiom.Feature;

public interface IFeatureDefinitionStore
{
    ValueTask<ImmutableArray<FeatureDefinition>> GetListAsync();
    ValueTask<FeatureDefinition?> FindAsync(string name);
}