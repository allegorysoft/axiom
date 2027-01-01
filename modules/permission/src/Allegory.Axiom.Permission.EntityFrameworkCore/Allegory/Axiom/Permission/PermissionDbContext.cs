using System.Collections.Generic;
using Allegory.Axiom.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Allegory.Axiom.Permission;

public class PermissionDbContext(
    DbContextOptions<PermissionDbContext> options) :
    DbContext(options),
    IModelBuilderContributorProvider
{
    public static IList<IModelBuilderContributor> Contributors { get; } =
    [
        PermissionRelationalModelBuilderContributor.Instance
    ];

    public DbSet<PermissionGroupDefinitionRecord> PermissionGroupDefinitions => Set<PermissionGroupDefinitionRecord>();
    public DbSet<PermissionDefinitionRecord> PermissionDefinitions => Set<PermissionDefinitionRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ConfigureAxiom(this);
    }
}