
namespace Ilanga.InformationSystem.Infrastructure.Data.Configurations
{
    internal class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
    {
        public void Configure(EntityTypeBuilder<UserRole> builder)
        {
            builder.HasKey(r => new { r.UserId, r.RoleId });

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

            builder.HasQueryFilter(x => !x.IsDeleted);

            builder.ToTable("UserRoles");
        }
    }
}
