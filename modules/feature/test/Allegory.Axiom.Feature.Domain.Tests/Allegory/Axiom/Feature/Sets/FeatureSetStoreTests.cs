using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Allegory.Axiom.UnitOfWork;
using Microsoft.Extensions.Caching.Hybrid;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Feature;

public class FeatureSetStoreTests(IntegrationTestFixture fixture) : UnitOfWorkIntegrationTest(fixture)
{
    protected IFeatureSetStore Store => Fixture.Service<IFeatureSetStore>();
    protected IFeatureSetRecordRepository Repository => Fixture.Service<IFeatureSetRecordRepository>();

    protected IFeatureSetAssignmentRecordRepository AssignmentRepository =>
        Fixture.Service<IFeatureSetAssignmentRecordRepository>();

    protected HybridCache HybridCache => Fixture.Service<HybridCache>();

    protected FeatureSetCacheKeyNormalizer CacheKeyNormalizer =>
        Fixture.Service<FeatureSetCacheKeyNormalizer>();

    // GetListAsync

    [Fact]
    public async Task ShouldGetList()
    {
        var countBefore = 0;
        await Fixture.RunInUnitOfWorkAsync(async _ => { countBefore = (await Store.GetListAsync()).Count; },
            options: UnitOfWorkOptions.RequiresNew);

        var set1 = await SeedFeatureSetAsync("Store_GetList_First");
        var set2 = await SeedFeatureSetAsync("Store_GetList_Second");

        IReadOnlyList<FeatureSet>? result = null;
        await Fixture.RunInUnitOfWorkAsync(async _ => { result = await Store.GetListAsync(); },
            options: UnitOfWorkOptions.RequiresNew);

        result.ShouldNotBeNull();
        result.Count.ShouldBe(countBefore + 2);
        result.ShouldContain(new FeatureSet(set1.Id, set1.Name));
        result.ShouldContain(new FeatureSet(set2.Id, set2.Name));
    }

    // FindAsync(Guid)

    [Fact]
    public async Task ShouldFindById()
    {
        var set = await SeedFeatureSetAsync("Store_FindById");

        FeatureSet? result = null;
        await Fixture.RunInUnitOfWorkAsync(async _ => { result = await Store.FindAsync(set.Id); },
            options: UnitOfWorkOptions.RequiresNew);

        result.ShouldNotBeNull();
        result.Id.ShouldBe(set.Id);
        result.Name.ShouldBe(set.Name);
    }

    [Fact]
    public async Task ShouldReturnNullWhenFeatureSetNotFoundById()
    {
        FeatureSet? result = null;
        await Fixture.RunInUnitOfWorkAsync(async _ => { result = await Store.FindAsync(Guid.NewGuid()); },
            options: UnitOfWorkOptions.RequiresNew);

        result.ShouldBeNull();
    }

    // FindAsync(string)

    [Fact]
    public async Task ShouldFindByName()
    {
        var set = await SeedFeatureSetAsync("Store_FindByName");

        FeatureSet? result = null;
        await Fixture.RunInUnitOfWorkAsync(async _ => { result = await Store.FindAsync(set.Name); },
            options: UnitOfWorkOptions.RequiresNew);

        result.ShouldNotBeNull();
        result.Id.ShouldBe(set.Id);
        result.Name.ShouldBe(set.Name);
    }

    [Fact]
    public async Task ShouldReturnNullWhenFeatureSetNotFoundByName()
    {
        FeatureSet? result = null;
        await Fixture.RunInUnitOfWorkAsync(async _ => { result = await Store.FindAsync("Store_NonExistent"); },
            options: UnitOfWorkOptions.RequiresNew);

        result.ShouldBeNull();
    }

    // FindAssignment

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

    [Fact]
    public async Task ShouldReturnOpenEndedAssignmentWhenEndIsNull()
    {
        var tenantId = Guid.NewGuid();
        var featureSetId = Guid.NewGuid();
        var start = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        await SeedAssignmentAsync(tenantId, featureSetId, start);

        var assignment = await Store.FindAssignmentAsync(tenantId);

        assignment.ShouldNotBeNull();
        assignment.FeatureSetId.ShouldBe(featureSetId);
        assignment.Start.ShouldBe(start);
        assignment.End.ShouldBeNull();
    }

    [Fact]
    public async Task ShouldIsolateAssignmentsByTenant()
    {
        var tenantId1 = Guid.NewGuid();
        var tenantId2 = Guid.NewGuid();
        var featureSetId1 = Guid.NewGuid();
        var featureSetId2 = Guid.NewGuid();
        var start = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        await SeedAssignmentAsync(tenantId1, featureSetId1, start);
        await SeedAssignmentAsync(tenantId2, featureSetId2, start, start.AddMonths(3));

        var assignment1 = await Store.FindAssignmentAsync(tenantId1);
        var assignment2 = await Store.FindAssignmentAsync(tenantId2);

        assignment1.ShouldNotBeNull();
        assignment1.FeatureSetId.ShouldBe(featureSetId1);
        assignment1.End.ShouldBeNull();

        assignment2.ShouldNotBeNull();
        assignment2.FeatureSetId.ShouldBe(featureSetId2);
        assignment2.End.ShouldBe(start.AddMonths(3));

        (await Store.FindAssignmentAsync(Guid.NewGuid())).ShouldBeNull();
    }

    [Fact]
    public async Task ShouldCacheAssignment()
    {
        var tenantId = Guid.NewGuid();
        var featureSetId = Guid.NewGuid();
        var start = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var end = start.AddMonths(6);

        await SeedAssignmentAsync(tenantId, featureSetId, start, end);

        // populates cache
        await Store.FindAssignmentAsync(tenantId);

        var cache = await HybridCache.GetOrCreateAsync(
            CacheKeyNormalizer.NormalizeAssignment(tenantId),
            static _ => ValueTask.FromResult<FeatureSetAssignment?>(null),
            new HybridCacheEntryOptions {Flags = HybridCacheEntryFlags.DisableUnderlyingData},
            cancellationToken: CancellationToken.None);

        cache.ShouldNotBeNull();
        cache!.FeatureSetId.ShouldBe(featureSetId);
        cache.Start.ShouldBe(start);
        cache.End.ShouldBe(end);
    }

    [Fact]
    public async Task ShouldReturnSameInstanceFromCache()
    {
        var tenantId = Guid.NewGuid();

        await SeedAssignmentAsync(
            tenantId,
            Guid.NewGuid(),
            new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc));

        var result1 = await Store.FindAssignmentAsync(tenantId);
        var result2 = await Store.FindAssignmentAsync(tenantId);

        result1.ShouldNotBeNull();
        result1.ShouldBeSameAs(result2);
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