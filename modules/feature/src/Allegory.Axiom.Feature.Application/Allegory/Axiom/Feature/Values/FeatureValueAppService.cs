using System.Linq;
using System.Threading.Tasks;
using Allegory.Axiom.DependencyInjection;

namespace Allegory.Axiom.Feature;

public class FeatureValueAppService(
    IFeatureDefinitionStore definitionStore,
    IFeatureValueManager valueManager) :
    ISingletonService
{
    protected IFeatureDefinitionStore DefinitionStore { get; } = definitionStore;
    protected IFeatureValueManager ValueManager { get; } = valueManager;

    public virtual async ValueTask<FeatureValueOutputDto> GetAsync(FeatureValueIdentifier identifier)
    {
        // Check if (identifier.IsHostSide and AuthorizationService(ManageHostSideFeatures))

        var definitions = await DefinitionStore.GetListAsync();

        var result = await ValueManager.FindAsync(definitions, identifier);

        return new FeatureValueOutputDto(
            result
                .Where(x => x.Value != null)
                .Select(x => new FeatureValueOutputItemDto(x.Key, x.Value!.Value)));
    }

    public virtual async Task SetAsync(FeatureValueInputDto input)
    {
    }
}