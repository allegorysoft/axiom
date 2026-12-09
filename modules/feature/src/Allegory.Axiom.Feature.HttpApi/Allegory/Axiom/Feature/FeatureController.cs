using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace Allegory.Axiom.Feature;

[Route("api/feature-management/features")]
public sealed class FeatureController : FeatureControllerBase
{
    [HttpPatch]
    public Task SetAsync(FeatureInputDto input)
    {
        // Upsert feature values
        return Task.CompletedTask;
    }
}