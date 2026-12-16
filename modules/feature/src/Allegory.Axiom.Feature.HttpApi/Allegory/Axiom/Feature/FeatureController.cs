using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Allegory.Axiom.Feature;

[Tags("Features")]
[Route("api/feature-management/features/{name}")]
public class FeatureController(FeatureValueAppService appService) : FeatureControllerBase
{
    protected FeatureValueAppService AppService { get; } = appService;

    [HttpGet]
    public virtual ValueTask<FeatureValueOutputDto> GetAsync(
        string name,
        [FromQuery] string? key = null) =>
        AppService.GetAsync(new FeatureValueIdentifier(name, key));

    [HttpPatch]
    public virtual Task SetAsync(
        string name,
        FeatureValueInputDto input,
        [FromQuery] string? key = null) =>
        AppService.SetAsync(new FeatureValueIdentifier(name, key), input);
}