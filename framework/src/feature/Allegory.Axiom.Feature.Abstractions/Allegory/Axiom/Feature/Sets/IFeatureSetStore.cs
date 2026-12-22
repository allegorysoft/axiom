using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Allegory.Axiom.Feature;

public interface IFeatureSetStore
{
    Task<IReadOnlyList<FeatureSet>> GetListAsync();

    Task<FeatureSet?> FindAsync(Guid id);

    Task<FeatureSet?> FindAsync(string name);

    Task AssignAsync(Guid tenantId, FeatureSetAssignment? assignment);

    ValueTask<FeatureSetAssignment?> FindAssignmentAsync(Guid tenantId);
}