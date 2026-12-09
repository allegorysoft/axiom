using System;
using Allegory.Axiom.Domain.Repositories;

namespace Allegory.Axiom.Feature;

public interface IFeatureValueRecordRepository : IRepository<FeatureValueRecord, Guid>;