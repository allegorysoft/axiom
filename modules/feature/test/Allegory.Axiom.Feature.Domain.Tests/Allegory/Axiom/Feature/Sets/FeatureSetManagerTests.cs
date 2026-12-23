using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Allegory.Axiom.Domain.Entities;
using Allegory.Axiom.Domain.Repositories;
using Allegory.Axiom.Exceptions;
using Allegory.Axiom.UnitOfWork;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Feature;

public class FeatureSetManagerTests(IntegrationTestFixture fixture) : SharedIntegrationTest(fixture)
{
    protected FeatureSetManager Manager => Fixture.Service<FeatureSetManager>();
    protected IFeatureSetRecordRepository Repository => Fixture.Service<IFeatureSetRecordRepository>();

    protected IFeatureSetAssignmentRecordRepository AssignmentRepository =>
        Fixture.Service<IFeatureSetAssignmentRecordRepository>();

    // CreateAsync

    [Fact]
    public async Task ShouldCreateFeatureSet()
    {
        FeatureSetRecord? result = null;
        await Fixture.RunInUnitOfWorkAsync(async _ => { result = await Manager.CreateAsync("Manager_Create"); },
            options: UnitOfWorkOptions.RequiresNew);

        result.ShouldNotBeNull();
        result.Name.ShouldBe("Manager_Create");
    }

    [Fact]
    public async Task ShouldThrowWhenCreatingFeatureSetWithExistingName()
    {
        await SeedFeatureSetAsync("Manager_Create_Duplicate");

        var exception = await Should.ThrowAsync<BusinessException>(async () =>
        {
            await Fixture.RunInUnitOfWorkAsync(_ => Manager.CreateAsync("Manager_Create_Duplicate"),
                options: UnitOfWorkOptions.RequiresNew);
        });

        exception.Code.ShouldBe(FeatureExceptionCodes.SetAlreadyExists);
    }

    // ChangeNameAsync

    [Fact]
    public async Task ShouldChangeName()
    {
        var set = await SeedFeatureSetAsync("Manager_ChangeName_Old");

        await Fixture.RunInUnitOfWorkAsync(async _ =>
        {
            var entity = await Repository.GetAsync(set.Id);
            await Manager.ChangeNameAsync(entity, "Manager_ChangeName_New");
        }, options: UnitOfWorkOptions.RequiresNew);

        var persisted = await FindFeatureSetRecordAsync(set.Id);

        persisted.ShouldNotBeNull();
        persisted.Name.ShouldBe("Manager_ChangeName_New");
    }

    [Fact]
    public async Task ShouldThrowWhenChangingNameToExistingName()
    {
        var set1 = await SeedFeatureSetAsync("Manager_ChangeName_Duplicate_Source");
        var set2 = await SeedFeatureSetAsync("Manager_ChangeName_Duplicate_Target");

        var exception = await Should.ThrowAsync<BusinessException>(async () =>
        {
            await Fixture.RunInUnitOfWorkAsync(async _ =>
            {
                var entity = await Repository.GetAsync(set1.Id);
                await Manager.ChangeNameAsync(entity, set2.Name);
            }, options: UnitOfWorkOptions.RequiresNew);
        });

        exception.Code.ShouldBe(FeatureExceptionCodes.SetAlreadyExists);

        var persisted = await FindFeatureSetRecordAsync(set1.Id);
        persisted.ShouldNotBeNull();
        persisted.Name.ShouldBe(set1.Name);
    }

    [Fact]
    public async Task ShouldAllowChangingNameToSameName()
    {
        var set = await SeedFeatureSetAsync("Manager_ChangeName_Same");

        await Fixture.RunInUnitOfWorkAsync(async _ =>
        {
            var entity = await Repository.GetAsync(set.Id);
            await Manager.ChangeNameAsync(entity, entity.Name);
        }, options: UnitOfWorkOptions.RequiresNew);

        var persisted = await FindFeatureSetRecordAsync(set.Id);
        persisted.ShouldNotBeNull();
        persisted.Name.ShouldBe(set.Name);
    }

    // AssignAsync

    [Fact]
    public async Task ShouldAssignFeatureSetToTenant()
    {
        var set = await SeedFeatureSetAsync("Manager_Assign_New");
        var tenantId = Guid.NewGuid();
        var start = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var end = start.AddMonths(6);

        await Fixture.RunInUnitOfWorkAsync(
            _ => Manager.AssignAsync(tenantId, new FeatureSetAssignment(set.Id, start, end)),
            options: UnitOfWorkOptions.RequiresNew);

        var entity = await FindAssignmentRecordAsync(tenantId);

        entity.ShouldNotBeNull();
        entity.FeatureSetId.ShouldBe(set.Id);
        entity.TenantId.ShouldBe(tenantId);
        entity.Start.ShouldBe(start);
        entity.End.ShouldBe(end);
    }

    [Fact]
    public async Task ShouldUpdateAssignmentWhenAssignedAgain()
    {
        var set1 = await SeedFeatureSetAsync("Manager_Assign_Update_Source");
        var set2 = await SeedFeatureSetAsync("Manager_Assign_Update_Target");
        var tenantId = Guid.NewGuid();
        var start1 = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var start2 = start1.AddMonths(1);
        var end2 = start2.AddMonths(6);

        await SeedAssignmentAsync(tenantId, set1.Id, start1, start1.AddMonths(3));

        await Fixture.RunInUnitOfWorkAsync(
            _ => Manager.AssignAsync(tenantId, new FeatureSetAssignment(set2.Id, start2, end2)),
            options: UnitOfWorkOptions.RequiresNew);

        var entity = await FindAssignmentRecordAsync(tenantId);

        entity.ShouldNotBeNull();
        entity.FeatureSetId.ShouldBe(set2.Id);
        entity.Start.ShouldBe(start2);
        entity.End.ShouldBe(end2);
    }

    [Fact]
    public async Task ShouldRemoveAssignmentWhenAssignedNull()
    {
        var set = await SeedFeatureSetAsync("Manager_Assign_Remove");
        var tenantId = Guid.NewGuid();
        var start = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        await SeedAssignmentAsync(tenantId, set.Id, start, start.AddMonths(6));

        await Fixture.RunInUnitOfWorkAsync(
            _ => Manager.AssignAsync(tenantId, null),
            options: UnitOfWorkOptions.RequiresNew);

        (await FindAssignmentRecordAsync(tenantId)).ShouldBeNull();
    }

    [Fact]
    public async Task ShouldNotThrowWhenAssigningNullWithoutExistingAssignment()
    {
        var tenantId = Guid.NewGuid();

        await Fixture.RunInUnitOfWorkAsync(
            _ => Manager.AssignAsync(tenantId, null),
            options: UnitOfWorkOptions.RequiresNew);

        (await FindAssignmentRecordAsync(tenantId)).ShouldBeNull();
    }

    [Fact]
    public async Task ShouldThrowWhenAssigningNonExistentFeatureSet()
    {
        var tenantId = Guid.NewGuid();

        await Should.ThrowAsync<EntityNotFoundException>(async () =>
        {
            await Fixture.RunInUnitOfWorkAsync(
                _ => Manager.AssignAsync(
                    tenantId,
                    new FeatureSetAssignment(
                        Guid.NewGuid(),
                        new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc))),
                options: UnitOfWorkOptions.RequiresNew);
        });

        (await FindAssignmentRecordAsync(tenantId)).ShouldBeNull();
    }

    // MoveAssigneesAsync

    [Fact]
    public async Task ShouldMoveAssignees()
    {
        var source = await SeedFeatureSetAsync("Manager_Move_Source");
        var target = await SeedFeatureSetAsync("Manager_Move_Target");
        var tenantId1 = Guid.NewGuid();
        var tenantId2 = Guid.NewGuid();
        var tenantId3 = Guid.NewGuid();
        var start = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        await SeedAssignmentAsync(tenantId1, source.Id, start);
        await SeedAssignmentAsync(tenantId2, source.Id, start);
        await SeedAssignmentAsync(tenantId3, target.Id, start);

        await Fixture.RunInUnitOfWorkAsync(
            _ => Manager.MoveAssigneesAsync(source.Id, target.Id),
            options: UnitOfWorkOptions.RequiresNew);

        (await FindAssignmentRecordAsync(tenantId1))!.FeatureSetId.ShouldBe(target.Id);
        (await FindAssignmentRecordAsync(tenantId2))!.FeatureSetId.ShouldBe(target.Id);
        (await FindAssignmentRecordAsync(tenantId3))!.FeatureSetId.ShouldBe(target.Id);

        IReadOnlyList<FeatureSetAssignmentRecord>? remaining = null;
        await Fixture.RunInUnitOfWorkAsync(async _ =>
        {
            remaining = await AssignmentRepository.GetListAsync(e => e.FeatureSetId == source.Id);
        }, options: UnitOfWorkOptions.RequiresNew);

        remaining.ShouldNotBeNull();
        remaining.Count.ShouldBe(0);
    }

    [Fact]
    public async Task ShouldThrowWhenMovingAssigneesFromNonExistentFeatureSet()
    {
        var target = await SeedFeatureSetAsync("Manager_Move_SourceNotFound");

        await Should.ThrowAsync<EntityNotFoundException>(async () =>
        {
            await Fixture.RunInUnitOfWorkAsync(
                _ => Manager.MoveAssigneesAsync(Guid.NewGuid(), target.Id),
                options: UnitOfWorkOptions.RequiresNew);
        });
    }

    [Fact]
    public async Task ShouldThrowWhenMovingAssigneesToNonExistentFeatureSet()
    {
        var source = await SeedFeatureSetAsync("Manager_Move_TargetNotFound");
        var tenantId = Guid.NewGuid();
        var start = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        await SeedAssignmentAsync(tenantId, source.Id, start);

        await Should.ThrowAsync<EntityNotFoundException>(async () =>
        {
            await Fixture.RunInUnitOfWorkAsync(
                _ => Manager.MoveAssigneesAsync(source.Id, Guid.NewGuid()),
                options: UnitOfWorkOptions.RequiresNew);
        });

        (await FindAssignmentRecordAsync(tenantId))!.FeatureSetId.ShouldBe(source.Id);
    }

    protected virtual async Task<FeatureSetRecord> SeedFeatureSetAsync(string name)
    {
        var record = new FeatureSetRecord(name);

        await Fixture.RunInUnitOfWorkAsync(async _ => { await Repository.AddAsync(record); },
            options: UnitOfWorkOptions.RequiresNew);

        FeatureSetRecord? persisted = null;
        await Fixture.RunInUnitOfWorkAsync(async _ => { persisted = await Repository.FindAsync(e => e.Name == name); },
            options: UnitOfWorkOptions.RequiresNew);

        persisted.ShouldNotBeNull();
        return persisted!;
    }

    protected virtual async Task<FeatureSetRecord?> FindFeatureSetRecordAsync(Guid id)
    {
        FeatureSetRecord? result = null;

        await Fixture.RunInUnitOfWorkAsync(
            async _ => { result = await Repository.FindAsync(e => e.Id == id); },
            options: UnitOfWorkOptions.RequiresNew);

        return result;
    }

    protected virtual async Task<FeatureSetAssignmentRecord?> FindAssignmentRecordAsync(Guid tenantId)
    {
        FeatureSetAssignmentRecord? result = null;

        await Fixture.RunInUnitOfWorkAsync(
            async _ => { result = await AssignmentRepository.FindAsync(e => e.TenantId == tenantId); },
            options: UnitOfWorkOptions.RequiresNew);

        return result;
    }

    protected virtual async Task SeedAssignmentAsync(
        Guid tenantId,
        Guid featureSetId,
        DateTime start,
        DateTime? end = null)
    {
        await Fixture.RunInUnitOfWorkAsync(async _ =>
        {
            await AssignmentRepository.AddAsync(new FeatureSetAssignmentRecord
            {
                FeatureSetId = featureSetId,
                TenantId = tenantId,
                Start = start,
                End = end
            });
        }, options: UnitOfWorkOptions.RequiresNew);
    }
}
