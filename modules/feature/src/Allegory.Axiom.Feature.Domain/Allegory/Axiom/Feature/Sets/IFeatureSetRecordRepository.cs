using System;
using Allegory.Axiom.Domain.Repositories;

namespace Allegory.Axiom.Feature;

public interface IFeatureSetRecordRepository : IRepository<FeatureSetRecord, Guid>;