using Allegory.Axiom.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Allegory.Axiom.Feature;

public class FeatureRelationalModelBuilderContributor : FeatureModelBuilderContributorBase
{
    public static readonly IModelBuilderContributor Instance = new FeatureRelationalModelBuilderContributor();

    private FeatureRelationalModelBuilderContributor() { }

    protected override void ContributeCore(ModelBuilder builder, DbContext context)
    {
        if (FeatureDefaults.IsSynchronizationEnabled)
        {
            builder.Entity<FeatureDefinitionRecord>(e =>
            {
                e.ToTable(FeatureDefaults.TablePrefix + "FeatureDefinitions", FeatureDefaults.Schema);
            });
        }

        builder.Entity<FeatureValueRecord>(e =>
        {
            e.ToTable(FeatureDefaults.TablePrefix + "FeatureValues", FeatureDefaults.Schema);
        });

        builder.Entity<FeatureSetRecord>(e =>
        {
            e.ToTable(FeatureDefaults.TablePrefix + "FeatureSets", FeatureDefaults.Schema);
        });

        builder.Entity<FeatureSetAssignmentRecord>(e =>
        {
            e.ToTable(FeatureDefaults.TablePrefix + "FeatureSetAssignments", FeatureDefaults.Schema);
        });
    }
}