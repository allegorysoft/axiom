using System;
using Allegory.Axiom.Domain.Repositories;

namespace Allegory.Axiom.Feature;

public interface IFeatureSetAssignmentRecordRepository : IRepository<FeatureSetAssignmentRecord, Guid>;