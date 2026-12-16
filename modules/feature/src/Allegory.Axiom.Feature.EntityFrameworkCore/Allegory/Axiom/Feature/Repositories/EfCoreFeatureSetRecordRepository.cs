using System;
using Allegory.Axiom.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Allegory.Axiom.Feature;

public class EfCoreFeatureSetRecordRepository<TDbContext>(
    IServiceProvider serviceProvider) :
    EfCoreRepository<TDbContext, FeatureSetRecord, Guid>(serviceProvider),
    IFeatureSetRecordRepository
    where TDbContext : DbContext;
