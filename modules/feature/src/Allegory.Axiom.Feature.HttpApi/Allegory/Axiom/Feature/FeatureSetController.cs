using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Allegory.Axiom.Feature;

[Tags("Feature Sets")]
[Route(Route)]
//[Authorize(FeaturePermissions.Set.Default)]
public class FeatureSetController(FeatureSetAppService appService) : FeatureControllerBase
{
    protected const string Route = "api/feature-management/sets";

    protected FeatureSetAppService AppService { get; } = appService;

    [HttpGet]
    public virtual Task<IReadOnlyList<FeatureSetDto>> GetListAsync()
    {
        return AppService.GetListAsync();
    }

    [HttpGet("{id:guid}")]
    public virtual Task<FeatureSetDto> GetAsync(Guid id)
    {
        return AppService.GetAsync(id);
    }

    [HttpPost]
    public virtual async Task<Created<Guid>> CreateAsync(FeatureSetCreateUpdateDto input)
    {
        var id = await AppService.CreateAsync(input);
        return TypedResults.Created($"/{Route}/{id}", id);
    }

    [HttpPut("{id:guid}")]
    public virtual async Task<NoContent> UpdateAsync(Guid id, FeatureSetCreateUpdateDto input)
    {
        await AppService.UpdateAsync(id, input);
        return TypedResults.NoContent();
    }

    [HttpDelete("{id:guid}")]
    public virtual async Task<NoContent> DeleteAsync(Guid id)
    {
        await AppService.DeleteAsync(id);
        return TypedResults.NoContent();
    }

    [HttpGet("assignment/{tenantId:guid}")]
    public virtual ValueTask<FeatureSetAssignmentDto?> FindAssignmentAsync(Guid tenantId)
    {
        return AppService.FindAssignmentAsync(tenantId);
    }

    [HttpPost("assignment/{tenantId:guid}")]
    public virtual async Task<NoContent> AssignAsync(Guid tenantId, FeatureSetAssignmentDto? input)
    {
        await AppService.AssignAsync(tenantId, input);
        return TypedResults.NoContent();
    }

    [HttpPost("{id:guid}/move-assignees/{destinationId:guid}")]
    public virtual async Task<NoContent> MoveAssigneesAsync(Guid id, Guid destinationId)
    {
        await AppService.MoveAssigneesAsync(id, destinationId);
        return TypedResults.NoContent();
    }
}