using Allegory.Axiom.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MongoDB.EntityFrameworkCore.Extensions;

namespace Allegory.Axiom.Permission;

public class PermissionMongoDbModelBuilderContributor : PermissionModelBuilderContributorBase
{
    public static readonly IModelBuilderContributor Instance = new PermissionMongoDbModelBuilderContributor();

    private PermissionMongoDbModelBuilderContributor() { }

    protected override void ContributeCore(ModelBuilder builder, DbContext context)
    {
        if (PermissionDefaults.IsSynchronizationEnabled)
        {
            builder.Entity<PermissionGroupDefinitionRecord>(e =>
            {
                e.ToCollection(PermissionDefaults.TablePrefix + "PermissionGroups");
            });

            builder.Entity<PermissionDefinitionRecord>(e =>
            {
                e.ToCollection(PermissionDefaults.TablePrefix + "PermissionDefinitions");
            });
        }
    }
}
