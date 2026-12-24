using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;
using Allegory.Axiom.DependencyInjection;

namespace Allegory.Axiom.Feature;

public class MockFeatureSetStore : IFeatureSetStore, ISingletonService
{
    public ConcurrentDictionary<Guid, FeatureSetAssignment> Assignments { get; } = new();

    public Task<IReadOnlyList<FeatureSet>> GetListAsync()
    {
        return Task.FromResult<IReadOnlyList<FeatureSet>>(Array.Empty<FeatureSet>());
    }

    public Task<FeatureSet?> FindAsync(Guid id)
    {
        return Task.FromResult<FeatureSet?>(null);
    }

    public Task<FeatureSet?> FindAsync(string name)
    {
        return Task.FromResult<FeatureSet?>(null);
    }

    public Task AssignAsync(Guid tenantId, FeatureSetAssignment? assignment)
    {
        if (assignment is null)
        {
            Assignments.TryRemove(tenantId, out _);
        }
        else
        {
            Assignments[tenantId] = assignment;
        }

        return Task.CompletedTask;
    }

    public ValueTask<FeatureSetAssignment?> FindAssignmentAsync(Guid tenantId)
    {
        return Assignments.TryGetValue(tenantId, out var assignment)
            ? ValueTask.FromResult<FeatureSetAssignment?>(assignment)
            : ValueTask.FromResult<FeatureSetAssignment?>(null);
    }
}
