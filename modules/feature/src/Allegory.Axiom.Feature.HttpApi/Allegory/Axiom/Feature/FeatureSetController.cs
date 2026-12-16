using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Allegory.Axiom.Feature;

[Tags("Feature Sets")]
[Route("api/feature-management/feature-sets")]
public class FeatureSetController : FeatureControllerBase
{
    [HttpGet("{name}/{key?}")]
    public virtual Task GetAsync([FromRoute] FeatureValueIdentifier identifier) =>
        Task.CompletedTask;

    [HttpPatch]
    public virtual Task SetAsync(FeatureValueInputDto input) => Task.CompletedTask;
}