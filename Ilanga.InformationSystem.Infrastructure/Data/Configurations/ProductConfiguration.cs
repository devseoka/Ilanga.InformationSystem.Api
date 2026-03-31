using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ilanga.InformationSystem.Infrastructure.Data.Configurations
{
    internal class ProductConfiguration : DataModelBaseConfiguration<Product>
    {
        public static new void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                .HasMaxLength(DbColumnLengths.Medium)
                .IsRequired();

            builder
                .Property(x => x.ReleaseDate)
                .HasMaxLength(DbColumnLengths.Medium)
                .IsRequired();

            builder
                .HasIndex(x => x.Name)
                .IsUnique();
                

            builder.ToTable("Catalogs");
        }
    }
}
