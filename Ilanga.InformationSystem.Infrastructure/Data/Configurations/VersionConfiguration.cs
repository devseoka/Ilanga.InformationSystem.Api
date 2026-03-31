using Version = Ilanga.InformationSystem.Domain.Models.Version;

namespace Ilanga.InformationSystem.Infrastructure.Data.Configurations
{
    internal class VersionConfiguration : IEntityTypeConfiguration<Version>
    {
        public void Configure(EntityTypeBuilder<Version> builder)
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

            builder
                .Property(x => x.SeqNumber)
                .HasMaxLength(DbColumnLengths.Short)
                .HasDefaultValue(0)
                .IsRequired();

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(DbColumnLengths.Medium);
            builder.HasIndex(x => x.Name)
                .IsUnique();

            builder
                .Property(x => x.ReleaseDate)
                .HasMaxLength(DbColumnLengths.Medium)
                .IsRequired();

            builder.ToTable("Versions");
        }
    }
}
