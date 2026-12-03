using Allegory.Axiom.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MongoDB.EntityFrameworkCore.Extensions;

namespace Allegory.Axiom.Setting;

public class SettingMongoDbModelBuilderContributor : SettingModelBuilderContributorBase
{
    public static readonly IModelBuilderContributor Instance = new SettingMongoDbModelBuilderContributor();

    protected override void ContributeCore(ModelBuilder builder, DbContext context)
    {
        if (SettingDefaults.IsSynchronizationEnabled)
        {
            builder.Entity<SettingDefinitionRecord>(e =>
            {
                e.ToCollection(SettingDefaults.TablePrefix + "SettingDefinitions");
            });
        }

        builder.Entity<SettingValueRecord>(e =>
        {
            e.ToCollection(SettingDefaults.TablePrefix + "SettingValues");
        });
    }
}