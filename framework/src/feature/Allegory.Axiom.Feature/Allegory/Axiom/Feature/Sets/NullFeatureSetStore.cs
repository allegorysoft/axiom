using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Allegory.Axiom.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Allegory.Axiom.Feature;

[Dependency(Strategy = RegistrationStrategy.TryAdd)]
public class NullFeatureSetStore(
    ILogger<NullFeatureSetStore> logger) :
    IFeatureSetStore, ISingletonService
{
    public ILogger<NullFeatureSetStore> Logger { get; } = logger;

    public Task<IReadOnlyList<FeatureSet>> GetListAsync()
    {
        Logger.LogError("Feature set store is not configured");
        return Task.FromResult<IReadOnlyList<FeatureSet>>(Array.Empty<FeatureSet>());
    }

    public Task<FeatureSet?> FindAsync(Guid id)
    {
        Logger.LogError("Feature set store is not configured");
        return Task.FromResult<FeatureSet?>(null);
    }

    public Task<FeatureSet?> FindAsync(string name)
    {
        Logger.LogError("Feature set store is not configured");
        return Task.FromResult<FeatureSet?>(null);
    }

    public Task AssignAsync(Guid tenantId, FeatureSetAssignment? assignment)
    {
        Logger.LogError("Feature set store is not configured");
        return Task.CompletedTask;
    }

    public ValueTask<FeatureSetAssignment?> FindAssignmentAsync(Guid tenantId)
    {
        Logger.LogError("Feature set store is not configured");
        return ValueTask.FromResult<FeatureSetAssignment?>(null);
    }
}