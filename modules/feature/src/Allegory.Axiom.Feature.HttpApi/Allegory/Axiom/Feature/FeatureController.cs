using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Allegory.Axiom.Feature;

[Tags("Features")]
[Route("api/feature-management/features")]
public class FeatureController(FeatureAppService appService) : FeatureControllerBase
{
    protected FeatureAppService AppService { get; } = appService;

    [HttpGet("{name}/{key?}")]
    public virtual ValueTask<FeatureOutputDto> GetAsync([FromRoute] FeatureValueIdentifier identifier) =>
        AppService.GetAsync(identifier);

    [HttpPatch]
    public virtual Task SetAsync(FeatureInputDto input) => AppService.SetAsync(input);
}