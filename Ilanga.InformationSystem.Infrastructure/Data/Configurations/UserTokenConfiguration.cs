
namespace Ilanga.InformationSystem.Infrastructure.Data.Configurations
{
    internal class UserTokenConfiguration : IEntityTypeConfiguration<UserToken>
    {
        public void Configure(EntityTypeBuilder<UserToken> builder)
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
            
            builder.HasKey(t => new { t.UserId, t.LoginProvider, t.Name });

            builder.Property(t => t.LoginProvider).HasMaxLength(DbColumnLengths.Long);
            builder.Property(t => t.Name).HasMaxLength(DbColumnLengths.Long);

            builder.HasQueryFilter(x => !x.IsDeleted);

            builder.ToTable("UserTokens");
        }
    }
}
