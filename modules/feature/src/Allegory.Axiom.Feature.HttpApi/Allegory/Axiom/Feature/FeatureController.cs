using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Allegory.Axiom.Feature;

[Tags("Features")]
[Route("api/feature-management/features")]
public class FeatureController(FeatureValueAppService appService) : FeatureControllerBase
{
    protected FeatureValueAppService AppService { get; } = appService;

    [HttpGet("{name}/{key?}")]
    public virtual ValueTask<FeatureValueOutputDto> GetAsync(string name, string? key = null) =>
        AppService.GetAsync(new FeatureValueIdentifier(name, key));

    [HttpPatch]
    public virtual Task SetAsync(FeatureValueInputDto input) => AppService.SetAsync(input);
}