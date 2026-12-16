using System.Linq;
using System.Threading.Tasks;
using Allegory.Axiom.DependencyInjection;

namespace Allegory.Axiom.Feature;

//[Authorize]
public class FeatureValueAppService(
    IFeatureDefinitionStore definitionStore,
    IFeatureValueStore valueStore,
    IFeatureValueManager valueManager) :
    ISingletonService
{
    protected IFeatureDefinitionStore DefinitionStore { get; } = definitionStore;
    protected IFeatureValueStore ValueStore { get; } = valueStore;
    protected IFeatureValueManager ValueManager { get; } = valueManager;

    public virtual async ValueTask<FeatureValueOutputDto> GetAsync(FeatureValueIdentifier identifier)
    {
        await CheckAuthorizationAsync(identifier);

        var definitions = await DefinitionStore.GetListAsync();
        var result = await ValueManager.FindAsync(definitions, identifier);

        return new FeatureValueOutputDto(
            result
                .Where(x => x.Value != null)
                .Select(x => new FeatureValueOutputItemDto(x.Key, x.Value!.Value)));
    }

    public virtual async Task SetAsync(FeatureValueIdentifier identifier, FeatureValueInputDto input)
    {
        await CheckAuthorizationAsync(identifier);

        foreach (var feature in input.Features)
        {
            if (feature.Value is null)
            {
                await ValueStore.RemoveAsync(feature.Name, identifier);
                continue;
            }

            await ValueManager.SetAsync(feature.Name, identifier, feature.Value);
        }
    }

    protected virtual async Task CheckAuthorizationAsync(FeatureValueIdentifier identifier)
    {
        var policy = identifier.IsHostSide ? FeaturePermissions.Values.ManageHost : FeaturePermissions.Values.Manage;

        // AuthorizationService.AuthorizeAsync(policy)
    }
}