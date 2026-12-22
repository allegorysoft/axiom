using System;
using System.Threading.Tasks;
using Allegory.Axiom.DependencyInjection;
using Allegory.Axiom.Domain.Entities;
using Allegory.Axiom.Exceptions;

namespace Allegory.Axiom.Feature;

public class FeatureSetManager(
    IFeatureSetRecordRepository repository,
    IFeatureSetAssignmentRecordRepository assignmentRepository) :
    ISingletonService
{
    protected IFeatureSetRecordRepository Repository { get; } = repository;
    protected IFeatureSetAssignmentRecordRepository AssignmentRepository { get; } = assignmentRepository;

    public virtual async Task<FeatureSetRecord> CreateAsync(string name)
    {
        await CheckNameAsync(name);
        return new FeatureSetRecord(name);
    }

    public virtual async Task ChangeNameAsync(FeatureSetRecord set, string name)
    {
        await CheckNameAsync(name, set.Id);
        set.SetName(name);
    }

    protected virtual async Task CheckNameAsync(string name, Guid? existingId = null)
    {
        if (await Repository.AnyAsync(s => s.Name == name && s.Id != existingId))
        {
            throw new BusinessException(FeatureExceptionCodes.SetAlreadyExists);
        }
    }

    public virtual async Task AssignAsync(Guid tenantId, FeatureSetAssignment? assignment)
    {
        var entity = await AssignmentRepository.FindAsync(e => e.TenantId == tenantId);

        if (assignment is null)
        {
            if (entity is not null)
            {
                await AssignmentRepository.RemoveAsync(entity);
            }

            return;
        }

        await CheckFeatureSetExistsAsync(assignment.FeatureSetId);

        if (entity is null)
        {
            entity = new FeatureSetAssignmentRecord
            {
                FeatureSetId = assignment.FeatureSetId,
                TenantId = tenantId,
                Start = assignment.Start,
                End = assignment.End
            };

            await AssignmentRepository.AddAsync(entity);
        }
        else
        {
            entity.FeatureSetId = assignment.FeatureSetId;
            entity.Start = assignment.Start;
            entity.End = assignment.End;
        }
    }

    public virtual async Task MoveAssigneesAsync(Guid sourceId, Guid destinationId)
    {
        await CheckFeatureSetExistsAsync(sourceId);
        await CheckFeatureSetExistsAsync(destinationId);

        // Existing cached assignments are not invalidated here;
        // to affect changes we have to wait expiration for existing cached items.
        await AssignmentRepository.MoveAssigneesAsync(sourceId, destinationId);
    }

    protected virtual async Task CheckFeatureSetExistsAsync(Guid id)
    {
        if (!await Repository.AnyAsync(s => s.Id == id))
        {
            throw new EntityNotFoundException(id.ToString("D"));
        }
    }
}