using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace Allegory.Axiom.Feature;

[ApiController]
[Route("api/axiom/features")]
public sealed class FeatureController : ControllerBase
{
    [HttpPut]
    public Task SetAsync(FeatureInputDto input)
    {
        // Upsert feature values
        return Task.CompletedTask;
    }
}