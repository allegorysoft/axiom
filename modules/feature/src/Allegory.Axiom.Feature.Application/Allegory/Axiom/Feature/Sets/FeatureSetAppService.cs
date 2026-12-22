using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Allegory.Axiom.DependencyInjection;
using Allegory.Axiom.Domain.Repositories;

namespace Allegory.Axiom.Feature;

public class FeatureSetAppService(
    IFeatureSetRecordRepository repository,
    FeatureSetManager manager,
    IFeatureSetAssignmentRecordRepository assignmentRepository,
    IFeatureValueRecordRepository valueRepository) :
    ISingletonService
{
    protected IFeatureSetRecordRepository Repository { get; } = repository;
    protected FeatureSetManager Manager { get; } = manager;
    protected IFeatureSetAssignmentRecordRepository AssignmentRepository { get; } = assignmentRepository;
    protected IFeatureValueRecordRepository ValueRepository { get; } = valueRepository;

    public virtual async Task<IReadOnlyList<FeatureSetDto>> GetListAsync()
    {
        return (await Repository.GetListAsync())
            .Select(set => new FeatureSetDto(set.Id, set.Name))
            .ToArray();
    }

    public virtual async Task<FeatureSetDto> GetAsync(Guid id)
    {
        var set = await Repository.GetAsync(id);
        return new FeatureSetDto(set.Id, set.Name);
    }

    public virtual async Task<Guid> CreateAsync(FeatureSetCreateUpdateDto input)
    {
        var set = await Manager.CreateAsync(input.Name);
        await Repository.AddAsync(set);
        return set.Id;
    }

    public virtual async Task UpdateAsync(Guid id, FeatureSetCreateUpdateDto input)
    {
        var set = await Repository.GetAsync(id);
        await Manager.ChangeNameAsync(set, input.Name);
        await Repository.UpdateAsync(set);
    }

    public virtual async Task DeleteAsync(Guid id)
    {
        var set = await Repository.GetAsync(id);
        await Repository.RemoveAsync(set);

        // Existing cached assignments are not invalidated here;
        // to affect changes we have to wait expiration for existing cached items.
        await AssignmentRepository.ExecuteDeleteAsync(e => e.FeatureSetId == id);
        await ValueRepository.ExecuteDeleteAsync(e => e.Identifier == FeatureValueIdentifier.FeatureSet(id));
    }

    public virtual async ValueTask<FeatureSetAssignmentDto?> FindAssignmentAsync(Guid tenantId)
    {
        var entity = await AssignmentRepository.FindAsync(e => e.TenantId == tenantId);
        return entity == null ? null : new FeatureSetAssignmentDto(entity.FeatureSetId, entity.Start, entity.End);
    }

    public virtual async Task AssignAsync(Guid tenantId, FeatureSetAssignmentDto? input)
    {
        await Manager.AssignAsync(
            tenantId,
            input == null ? null : new FeatureSetAssignment(input.FeatureSetId, input.Start, input.End));
    }

    public virtual async Task MoveAssigneesAsync(Guid sourceId, Guid destinationId)
    {
        await Manager.MoveAssigneesAsync(sourceId, destinationId);
    }
}