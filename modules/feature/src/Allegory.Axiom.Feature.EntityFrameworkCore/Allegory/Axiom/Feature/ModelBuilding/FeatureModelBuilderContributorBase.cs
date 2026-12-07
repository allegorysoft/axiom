using Allegory.Axiom.EntityFrameworkCore;
using Allegory.Axiom.MultiTenancy;
using Microsoft.EntityFrameworkCore;

namespace Allegory.Axiom.Feature;

public abstract class FeatureModelBuilderContributorBase : IModelBuilderContributor
{
    public void Contribute(ModelBuilder builder, DbContext context)
    {
        if (!builder.TenancySide.HasFlag(TenancySide.Host))
        {
            return;
        }

        if (FeatureDefaults.IsSynchronizationEnabled)
        {
            builder.Entity<FeatureDefinitionRecord>(e =>
            {
                e.Property(p => p.Name)
                    .HasMaxLength(FeatureDefinitionRecord.MaxNameLength)
                    .IsRequired();

                e.Property(p => p.DefaultValue)
                    .HasMaxLength(FeatureDefinitionRecord.MaxDefaultValue);

                if (builder.ShouldCreateIndexes)
                {
                    e.HasIndex(p => new {p.Name}).IsUnique();
                }
            });
        }
        else
        {
            builder.Ignore<FeatureDefinitionRecord>();
        }

        ContributeCore(builder, context);
    }

    protected abstract void ContributeCore(ModelBuilder builder, DbContext context);
}