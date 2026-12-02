using System.Linq;
using System.Threading.Tasks;
using Allegory.Axiom.AspNetCore;
using Allegory.Axiom.DependencyInjection;

namespace Allegory.Axiom.Setting;

public class SettingApplicationEndpointContributor(
    ISettingDefinitionStore definitionStore,
    ISettingValueManager valueManager) :
    IApplicationEndpointContributor, ISingletonService
{
    protected ISettingDefinitionStore DefinitionStore { get; } = definitionStore;
    protected ISettingValueManager ValueManager { get; } = valueManager;

    public virtual async Task ContributeAsync(ApplicationEndpointContext context)
    {
        var definitions = await DefinitionStore.GetListAsync();
        var result = await ValueManager.FindAsync(definitions.Where(s => s.IsPublic));

        var values = result
            .Where(x => x.Value != null)
            .ToDictionary(x => x.Key, x => x.Value!.Value);

        context.Properties["settings"] = values;
    }
}