using System;
using System.Threading.Tasks;
using Allegory.Axiom.UnitOfWork;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Feature;

public class FeatureSetStoreTests(IntegrationTestFixture fixture) : UnitOfWorkIntegrationTest(fixture)
{
    protected IFeatureSetStore Store => Fixture.Service<IFeatureSetStore>();
    protected IFeatureSetAssignmentRecordRepository AssignmentRepository => Fixture.Service<IFeatureSetAssignmentRecordRepository>();

    [Fact]
    public async Task ShouldReturnNullWhenAssignmentNotExists()
    {
        (await Store.FindAssignmentAsync(Guid.NewGuid())).ShouldBeNull();
    }

    [Fact]
    public async Task ShouldReturnAssignmentWhenExists()
    {
        var tenantId = Guid.NewGuid();
        var featureSetId = Guid.NewGuid();
        var start = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var end = start.AddMonths(6);

        await SeedAssignmentAsync(tenantId, featureSetId, start, end);

        var assignment = await Store.FindAssignmentAsync(tenantId);

        assignment.ShouldNotBeNull();
        assignment!.FeatureSetId.ShouldBe(featureSetId);
        assignment.Start.ShouldBe(start);
        assignment.End.ShouldBe(end);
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
