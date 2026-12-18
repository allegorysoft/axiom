using System;
using System.Linq;
using System.Threading.Tasks;
using Allegory.Axiom.UnitOfWork;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Feature;

public class FeatureSetStoreTests(IntegrationTestFixture fixture) : UnitOfWorkIntegrationTest(fixture)
{
    protected IFeatureSetStore Store => Fixture.Service<IFeatureSetStore>();
    protected IFeatureSetRecordRepository Repository => Fixture.Service<IFeatureSetRecordRepository>();

    [Fact]
    public async Task ShouldReturnNullWhenSetNotExists()
    {
        (await Store.FindAsync(Guid.NewGuid())).ShouldBeNull();
        (await Store.FindAssignmentAsync(Guid.NewGuid())).ShouldBeNull();
    }

    [Fact]
    public async Task ShouldReturnSetWhenExists()
    {
        var set = await CreateSetAsync("TestFeatureSetStore_Find");

        var byId = await Store.FindAsync(set.Id);
        byId.ShouldNotBeNull();
        byId.Name.ShouldBe(set.Name);

        var byName = await Store.FindAsync(set.Name);
        byName.ShouldNotBeNull();
        byName.Id.ShouldBe(set.Id);

        var list = await Store.GetListAsync();
        list.Select(x => x.Id).ShouldContain(set.Id);
    }

    [Fact]
    public async Task ShouldAssignAndFindAssignment()
    {
        var set = await CreateSetAsync("TestFeatureSetStore_Assign");
        var tenantId = Guid.NewGuid();
        var start = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var end = start.AddMonths(6);

        await Fixture.RunInUnitOfWorkAsync(
            _ => Store.AssignAsync(tenantId, new FeatureSetAssignment(set.Id, start, end)),
            options: UnitOfWorkOptions.RequiresNew);

        var assignment = await Store.FindAssignmentAsync(tenantId);

        assignment.ShouldNotBeNull();
        assignment.FeatureSetId.ShouldBe(set.Id);
        assignment.Start.ShouldBe(start);
        assignment.End.ShouldBe(end);
    }

    [Fact]
    public async Task ShouldUpsertAssignment()
    {
        var set1 = await CreateSetAsync("TestFeatureSetStore_Upsert1");
        var set2 = await CreateSetAsync("TestFeatureSetStore_Upsert2");
        var tenantId = Guid.NewGuid();
        var start = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        await Fixture.RunInUnitOfWorkAsync(
            _ => Store.AssignAsync(tenantId, new FeatureSetAssignment(set1.Id, start)),
            options: UnitOfWorkOptions.RequiresNew);

        (await Store.FindAssignmentAsync(tenantId))!.FeatureSetId.ShouldBe(set1.Id);

        await Fixture.RunInUnitOfWorkAsync(
            _ => Store.AssignAsync(tenantId, new FeatureSetAssignment(set2.Id, start.AddMonths(1))),
            options: UnitOfWorkOptions.RequiresNew);

        var assignment = await Store.FindAssignmentAsync(tenantId);
        assignment.ShouldNotBeNull();
        assignment.FeatureSetId.ShouldBe(set2.Id);
        assignment.Start.ShouldBe(start.AddMonths(1));
    }

    [Fact]
    public async Task ShouldDeleteAssignmentWhenAssignedNull()
    {
        var set = await CreateSetAsync("TestFeatureSetStore_DeleteAssignment");
        var tenantId = Guid.NewGuid();
        var start = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        await Fixture.RunInUnitOfWorkAsync(
            _ => Store.AssignAsync(tenantId, new FeatureSetAssignment(set.Id, start)),
            options: UnitOfWorkOptions.RequiresNew);

        (await Store.FindAssignmentAsync(tenantId)).ShouldNotBeNull();

        await Fixture.RunInUnitOfWorkAsync(
            _ => Store.AssignAsync(tenantId, null),
            options: UnitOfWorkOptions.RequiresNew);

        (await Store.FindAssignmentAsync(tenantId)).ShouldBeNull();

        // deleting a non-existent assignment is a no-op
        await Fixture.RunInUnitOfWorkAsync(
            _ => Store.AssignAsync(tenantId, null),
            options: UnitOfWorkOptions.RequiresNew);

        (await Store.FindAssignmentAsync(tenantId)).ShouldBeNull();
    }

    protected virtual async Task<FeatureSetRecord> CreateSetAsync(string name)
    {
        var set = new FeatureSetRecord(name);

        await Fixture.RunInUnitOfWorkAsync(
            async _ => await Repository.AddAsync(set),
            options: UnitOfWorkOptions.RequiresNew);

        return set;
    }
}