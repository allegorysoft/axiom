using System.Linq;
using System.Threading.Tasks;
using Allegory.Axiom.AspNetCore;
using Allegory.Axiom.DependencyInjection;

namespace Allegory.Axiom.Feature;

public class FeatureApplicationEndpointContributor(
    IFeatureDefinitionStore definitionStore) :
    //IFeatureValueManager valueManager) :
    IApplicationEndpointContributor, ISingletonService
{
    protected IFeatureDefinitionStore DefinitionStore { get; } = definitionStore;
    // protected IFeatureValueManager ValueManager { get; } = valueManager;

    public virtual async Task ContributeAsync(ApplicationEndpointContext context)
    {
        var definitions = await DefinitionStore.GetListAsync();

        var values = definitions
            .Where(s => s.IsPublic)
            .ToDictionary(x => x.Name, x => x.DefaultValue?.Value);

        //var result = await ValueManager.FindAsync(definitions.Where(s => s.IsPublic));
        // var values = result
        //     .Where(x => x.Value != null)
        //     .ToDictionary(x => x.Key, x => x.Value!.Value);

        context.Properties["features"] = values;
    }
}