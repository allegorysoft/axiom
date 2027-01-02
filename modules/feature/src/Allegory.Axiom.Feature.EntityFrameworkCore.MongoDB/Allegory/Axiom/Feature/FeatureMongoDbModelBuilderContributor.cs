using Allegory.Axiom.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MongoDB.EntityFrameworkCore.Extensions;

namespace Allegory.Axiom.Feature;

public class FeatureMongoDbModelBuilderContributor : FeatureModelBuilderContributorBase
{
    public static readonly IModelBuilderContributor Instance = new FeatureMongoDbModelBuilderContributor();

    private FeatureMongoDbModelBuilderContributor() { }

    protected override void ContributeCore(ModelBuilder builder, DbContext context)
    {
        if (FeatureDefaults.IsSynchronizationEnabled)
        {
            builder.Entity<FeatureDefinitionRecord>(e =>
            {
                e.ToCollection(FeatureDefaults.TablePrefix + "FeatureDefinitions");
            });
        }

        builder.Entity<FeatureValueRecord>(e =>
        {
            e.ToCollection(FeatureDefaults.TablePrefix + "FeatureValues");
        });

        builder.Entity<FeatureSetRecord>(e =>
        {
            e.ToCollection(FeatureDefaults.TablePrefix + "FeatureSets");
        });

        builder.Entity<FeatureSetAssignmentRecord>(e =>
        {
            e.ToCollection(FeatureDefaults.TablePrefix + "FeatureSetAssignments");
        });
    }
}
