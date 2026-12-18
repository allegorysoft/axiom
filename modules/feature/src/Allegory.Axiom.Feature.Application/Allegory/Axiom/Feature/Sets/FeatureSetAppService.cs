using System;
using System.Linq;
using System.Threading.Tasks;
using Allegory.Axiom.Application;
using Allegory.Axiom.DependencyInjection;
using Allegory.Axiom.Domain.Repositories;

namespace Allegory.Axiom.Feature;

public class FeatureSetAppService(
    IFeatureSetRecordRepository repository,
    IFeatureSetStore store) :
    ISingletonService
{
    protected IFeatureSetRecordRepository Repository { get; } = repository;
    protected IFeatureSetStore Store { get; } = store;

    public virtual async Task<FeatureSetDto> GetAsync(Guid id)
    {
        var set = await Repository.GetAsync(id);
        return new FeatureSetDto(set.Id, set.Name);
    }

    public virtual async Task<PagedResultDto<FeatureSetDto>> GetListAsync(PagedRequestDto input)
    {
        var count = await Repository.GetCountAsync();

        var items = (await Repository.GetPagedListAsync(
                input.SkipCount,
                input.MaxResultCount))
            .Select(set => new FeatureSetDto(set.Id, set.Name)).ToArray();

        return new PagedResultDto<FeatureSetDto>(count, items);
    }

    public virtual async Task<Guid> CreateAsync(FeatureSetCreateUpdateDto input)
    {
        var set = new FeatureSetRecord(input.Name);
        await Repository.AddAsync(set);

        return set.Id;
    }

    public virtual async Task UpdateAsync(Guid id, FeatureSetCreateUpdateDto input)
    {
        var set = await Repository.GetAsync(id);
        set.SetName(input.Name);

        await Repository.UpdateAsync(set);
    }

    public virtual async Task DeleteAsync(Guid id)
    {
        var set = await Repository.GetAsync(id);
        await Repository.RemoveAsync(set);
    }

    public virtual async Task AssignAsync(Guid tenantId, FeatureSetAssignmentDto? input)
    {
        if (input != null)
        {
            await Repository.GetAsync(input.FeatureSetId);
        }

        await Store.AssignAsync(
            tenantId,
            input == null ? null : new FeatureSetAssignment(input.FeatureSetId, input.Start, input.End));
    }

    public virtual async ValueTask<FeatureSetAssignmentDto?> FindAssignmentAsync(Guid tenantId)
    {
        var result = await Store.FindAssignmentAsync(tenantId);
        return result == null ? null : new FeatureSetAssignmentDto(result.FeatureSetId, result.Start, result.End);
    }
}