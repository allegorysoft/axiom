using System;
using System.Threading;
using System.Threading.Tasks;
using Allegory.Axiom.Domain.Repositories;
using Microsoft.Extensions.Caching.Hybrid;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Feature;

public class FeatureSetAssignmentCacheInvalidatorTests(
    IntegrationTestFixture fixture) :
    SharedIntegrationTest(fixture)
{
    protected HybridCache HybridCache => Fixture.Service<HybridCache>();
    protected IFeatureSetStore Store => Fixture.Service<IFeatureSetStore>();

    protected FeatureSetCacheKeyNormalizer CacheKeyNormalizer =>
        Fixture.Service<FeatureSetCacheKeyNormalizer>();

    protected IFeatureSetAssignmentRecordRepository Repository =>
        Fixture.Service<IFeatureSetAssignmentRecordRepository>();

    [Fact]
    public async Task ShouldInvalidateCache()
    {
        var tenantId = Guid.NewGuid();
        var featureSetId = Guid.NewGuid();

        await Fixture.RunInUnitOfWorkAsync(async _ =>
        {
            await Repository.AddAsync(new FeatureSetAssignmentRecord
            {
                FeatureSetId = featureSetId,
                TenantId = tenantId,
                Start = DateTime.UtcNow
            });
        });

        // populates cache
        await Store.FindAssignmentAsync(tenantId);

        var result = await HybridCache.GetOrCreateAsync(
            CacheKeyNormalizer.NormalizeAssignment(tenantId),
            static _ => ValueTask.FromResult<FeatureSetAssignment?>(null),
            new HybridCacheEntryOptions {Flags = HybridCacheEntryFlags.DisableUnderlyingData},
            cancellationToken: CancellationToken.None);
        result.ShouldNotBeNull();
        result.FeatureSetId.ShouldBe(featureSetId);

        await Fixture.RunInUnitOfWorkAsync(async _ =>
        {
            var entity = await Repository.GetAsync(e => e.TenantId == tenantId);
            entity.FeatureSetId = Guid.NewGuid();
        });

        result = await HybridCache.GetOrCreateAsync(
            CacheKeyNormalizer.NormalizeAssignment(tenantId),
            static _ => ValueTask.FromResult<FeatureSetAssignment?>(null),
            new HybridCacheEntryOptions {Flags = HybridCacheEntryFlags.DisableUnderlyingData},
            cancellationToken: CancellationToken.None);
        result.ShouldBeNull();
    }
}
