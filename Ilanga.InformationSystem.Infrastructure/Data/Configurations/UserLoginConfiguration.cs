
namespace Ilanga.InformationSystem.Infrastructure.Data.Configurations
{
    internal class UserLoginConfiguration : IEntityTypeConfiguration<UserLogin>
    {
        public void Configure(EntityTypeBuilder<UserLogin> builder)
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

            builder
              .Property(x => x.DeletedAt)
              .HasMaxLength(DbColumnLengths.Medium)
              .IsRequired(false);

            builder.HasKey(l => new { l.LoginProvider, l.ProviderKey });

            builder.Property(l => l.LoginProvider).HasMaxLength(DbColumnLengths.MediumLong);
            builder.Property(l => l.ProviderKey).HasMaxLength(DbColumnLengths.MediumLong);

            builder.HasQueryFilter(x => !x.IsDeleted);

            builder.ToTable("UserLogins");
        }
    }
}
