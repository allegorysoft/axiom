using System.Collections.Generic;
using Allegory.Axiom.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Allegory.Axiom.Feature;

public class FeatureDbContext(
    DbContextOptions<FeatureDbContext> options) :
    DbContext(options),
    IModelBuilderContributorProvider
{
    public static IList<IModelBuilderContributor> Contributors { get; } =
    [
        FeatureRelationalModelBuilderContributor.Instance
    ];

    public DbSet<FeatureDefinitionRecord> FeatureDefinitions => Set<FeatureDefinitionRecord>();
    public DbSet<FeatureValueRecord> FeatureValues => Set<FeatureValueRecord>();
    public DbSet<FeatureSetRecord> FeatureSets => Set<FeatureSetRecord>();
    public DbSet<FeatureSetAssignmentRecord> FeatureSetAssignments => Set<FeatureSetAssignmentRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ConfigureAxiom(this);
    }
}