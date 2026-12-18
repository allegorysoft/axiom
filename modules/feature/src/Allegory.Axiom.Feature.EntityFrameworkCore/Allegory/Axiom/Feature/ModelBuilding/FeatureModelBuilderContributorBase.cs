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

        builder.Entity<FeatureValueRecord>(e =>
        {
            e.Property(p => p.Id).HasColumnOrder(0);

            e.Property(p => p.Name)
                .HasColumnOrder(1)
                .HasMaxLength(FeatureValueRecord.MaxNameLength)
                .IsRequired();

            e.ComplexProperty(p => p.Identifier, identifier =>
            {
                identifier.Property(p => p.Name)
                    .HasColumnOrder(2)
                    .HasColumnName("IdentifierName")
                    .HasMaxLength(FeatureValueRecord.MaxIdentifierNameLength)
                    .IsRequired();

                identifier.Property(p => p.Key)
                    .HasColumnOrder(3)
                    .HasColumnName("IdentifierKey")
                    .HasMaxLength(FeatureValueRecord.MaxIdentifierKeyLength);
            });

            e.Property(p => p.Value)
                .HasColumnOrder(4)
                .HasMaxLength(FeatureValueRecord.MaxValueLength)
                .IsRequired();

            if (builder.ShouldCreateIndexes)
            {
                e.HasIndex(p => new
                {
                    FeatureName = p.Name,
                    IdentifierName = p.Identifier.Name,
                    IdentifierKey = p.Identifier.Key
                }).IsUnique();

                e.HasIndex(p => new
                {
                    p.Identifier.Name,
                    p.Identifier.Key
                });
            }
        });

        builder.Entity<FeatureSetRecord>(e =>
        {
            e.Property(p => p.Name)
                .HasMaxLength(FeatureSetRecord.MaxNameLength)
                .IsRequired();

            if (builder.ShouldCreateIndexes)
            {
                e.HasIndex(p => p.Name).IsUnique();
            }
        });

        builder.Entity<FeatureSetAssignmentRecord>(e =>
        {
            e.Property(p => p.FeatureSetId).IsRequired();

            e.Property(p => p.TenantId).IsRequired();

            e.Property(p => p.Start).IsRequired();

            e.Property(p => p.End);

            if (builder.ShouldCreateIndexes)
            {
                e.HasIndex(p => p.TenantId).IsUnique();
            }
        });

        ContributeCore(builder, context);
    }

    protected abstract void ContributeCore(ModelBuilder builder, DbContext context);
}