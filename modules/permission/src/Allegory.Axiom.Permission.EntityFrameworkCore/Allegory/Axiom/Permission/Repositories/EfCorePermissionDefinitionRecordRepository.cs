using System;
using Allegory.Axiom.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Allegory.Axiom.Permission;

public class EfCorePermissionDefinitionRecordRepository<TDbContext>(
    IServiceProvider serviceProvider) :
    EfCoreRepository<TDbContext, PermissionDefinitionRecord, Guid>(serviceProvider),
    IPermissionDefinitionRecordRepository
    where TDbContext : DbContext;