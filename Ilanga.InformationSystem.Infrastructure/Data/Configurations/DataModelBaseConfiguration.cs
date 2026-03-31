using Ilanga.InformationSystem.Domain.Contracts;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ilanga.InformationSystem.Infrastructure.Data.Configurations
{
    internal class DataModelBaseConfiguration<T> : IEntityTypeConfiguration<T> where T :  DataModelBase, ITenantModel
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder
                .Property(x => x.IsDeleted)
                .HasMaxLength(DbColumnLengths.VeryShort)
                .HasDefaultValue(false)
                .IsRequired();

            builder
                .Property(x => x.CreatedAt)
                .HasMaxLength(DbColumnLengths.Medium)
                .ValueGeneratedOnAdd();

            builder
               .Property(x => x.UpdatedAt)
               .HasMaxLength(DbColumnLengths.Medium)
               .ValueGeneratedOnAddOrUpdate();              

            builder.Property(x => x.LUserUpdate)
                .IsRequired(false)
                .HasMaxLength(DbColumnLengths.Guid);

            builder.Property(x => x.LTenant)
                .IsRequired()
                .HasMaxLength(DbColumnLengths.Guid);

            builder
                .Property(x => x.SeqNumber)
                .HasMaxLength(DbColumnLengths.Short)
                .HasDefaultValue(0)
                .IsRequired();

            builder.HasIndex(x => new { x.LTenant, x.Id });
        }
    }
}
