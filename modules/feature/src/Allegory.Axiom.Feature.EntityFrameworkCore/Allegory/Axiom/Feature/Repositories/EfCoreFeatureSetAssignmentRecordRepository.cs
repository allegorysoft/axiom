using System;
using Allegory.Axiom.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Allegory.Axiom.Feature;

public class EfCoreFeatureSetAssignmentRecordRepository<TDbContext>(
    IServiceProvider serviceProvider) :
    EfCoreRepository<TDbContext, FeatureSetAssignmentRecord, Guid>(serviceProvider),
    IFeatureSetAssignmentRecordRepository
    where TDbContext : DbContext;
