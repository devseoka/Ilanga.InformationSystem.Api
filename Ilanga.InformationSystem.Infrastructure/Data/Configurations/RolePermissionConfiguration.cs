namespace Ilanga.InformationSystem.Infrastructure.Data.Configurations
{
    internal class RolePermissionConfiguration : IEntityTypeConfiguration<RoleClaim>
    {
        public void Configure(EntityTypeBuilder<RoleClaim> builder)
        {
            builder.HasKey(rc => rc.Id);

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

            builder.ToTable("RolePermission");
        }
    }
}
