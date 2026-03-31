using OS = Ilanga.InformationSystem.Domain.Models.OperatingSystem;

namespace Ilanga.InformationSystem.Infrastructure.Data.Configurations
{
    internal class OperatingSystemConfiguration : IEntityTypeConfiguration<OS>
    {
        public void Configure(EntityTypeBuilder<OS> builder)
        {
           
            builder.HasKey(x => x.Id);

            builder
                .Property(x => x.Name)
                .HasMaxLength(DbColumnLengths.Medium);

            builder
                .HasIndex(x => x.Name)
                .IsUnique();

            builder
                .Property(x => x.Description)
                .IsRequired()
                .HasMaxLength(DbColumnLengths.Long);


            builder
                .HasMany(x => x.Products)
                .WithOne()
                .HasForeignKey(x => x.LOperatingSystem)
                .IsRequired();
            builder
             .HasMany(x => x.Versions)
             .WithOne()
             .HasForeignKey(x => x.LOperatingSystem)
             .IsRequired();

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

            builder
                .Property(x => x.SeqNumber)
                .HasMaxLength(DbColumnLengths.Short)
                .HasDefaultValue(0)
                .IsRequired();

            builder.ToTable("OperatingSystems");
        }
    }
}
