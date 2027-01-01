using Allegory.Axiom.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Allegory.Axiom.Permission;

public class PermissionRelationalModelBuilderContributor : PermissionModelBuilderContributorBase
{
    public static readonly IModelBuilderContributor Instance = new PermissionRelationalModelBuilderContributor();

    private PermissionRelationalModelBuilderContributor() { }

    protected override void ContributeCore(ModelBuilder builder, DbContext context)
    {
        if (PermissionDefaults.IsSynchronizationEnabled)
        {
            builder.Entity<PermissionGroupDefinitionRecord>(e =>
            {
                e.ToTable(PermissionDefaults.TablePrefix + "PermissionGroupDefinitions", PermissionDefaults.Schema);
            });

            builder.Entity<PermissionDefinitionRecord>(e =>
            {
                e.ToTable(PermissionDefaults.TablePrefix + "PermissionDefinitions", PermissionDefaults.Schema);
            });
        }
    }
}