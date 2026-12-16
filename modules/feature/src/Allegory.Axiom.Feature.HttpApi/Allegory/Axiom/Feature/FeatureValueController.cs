using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Allegory.Axiom.Feature;

[Tags("Feature Values")]
[Route("api/feature-management/values/{identifierName}")]
//[Authorize]
public class FeatureValueController(FeatureValueAppService appService) : FeatureControllerBase
{
    protected FeatureValueAppService AppService { get; } = appService;

    [HttpGet]
    public virtual ValueTask<FeatureValueOutputDto> GetAsync(
        string identifierName,
        [FromQuery] string? identifierKey = null) =>
        AppService.GetAsync(new FeatureValueIdentifier(identifierName, identifierKey));

    [HttpPatch]
    public virtual Task SetAsync(
        string identifierName,
        FeatureValueInputDto input,
        [FromQuery] string? identifierKey = null) =>
        AppService.SetAsync(new FeatureValueIdentifier(identifierName, identifierKey), input);
}