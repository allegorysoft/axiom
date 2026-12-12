using System.Linq;
using System.Threading.Tasks;
using Allegory.Axiom.DependencyInjection;

namespace Allegory.Axiom.Feature;

public class FeatureAppService(
    IFeatureDefinitionStore definitionStore,
    IFeatureValueManager valueManager) :
    ISingletonService
{
    protected IFeatureDefinitionStore DefinitionStore { get; } = definitionStore;
    protected IFeatureValueManager ValueManager { get; } = valueManager;

    public virtual async ValueTask<FeatureOutputDto> GetAsync(FeatureValueIdentifier identifier)
    {
        // Check auth for identifier.IsHostSide()

        var definitions = await DefinitionStore.GetListAsync();

        var result = await ValueManager.FindAsync(definitions, identifier);

        return new FeatureOutputDto(
            result
                .Where(x => x.Value != null)
                .Select(x => new FeatureOutputValueDto(x.Key, x.Value!.Value)));
    }

    public virtual async Task SetAsync(FeatureInputDto input)
    {
    }
}