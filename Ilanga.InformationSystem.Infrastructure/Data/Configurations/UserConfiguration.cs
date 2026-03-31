

namespace Ilanga.InformationSystem.Infrastructure.Data.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd()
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

            builder
                .Property(x => x.LTenant)
                .IsRequired()
                .HasMaxLength(DbColumnLengths.Guid);

            builder.Property(u => u.ConcurrencyStamp).IsConcurrencyToken();
            builder.HasIndex(u => u.NormalizedUserName).IsUnique();
            builder.HasIndex(u => u.NormalizedEmail).IsUnique();

            builder.Property(u => u.UserName).HasMaxLength(DbColumnLengths.Long);
            builder.Property(u => u.NormalizedUserName).HasMaxLength(DbColumnLengths.Long);
            builder.Property(u => u.Email).HasMaxLength(DbColumnLengths.Long);
            builder.Property(u => u.NormalizedEmail).HasMaxLength(DbColumnLengths.Long);

            builder
              .Property(x => x.DeletedAt)
              .HasMaxLength(DbColumnLengths.Medium)
              .IsRequired(false);

            builder
                .HasMany<UserClaim>()
                .WithOne()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            builder
                .HasMany<UserLogin>()
                .WithOne()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            builder
                .HasMany<UserToken>()
                .WithOne()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            builder
                .HasMany<UserRole>()
                .WithOne()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            builder
                .HasMany(x => x.Transactions)
                .WithOne()
                .HasForeignKey(x => x.LUser)
                .OnDelete(DeleteBehavior.NoAction)
                .IsRequired();

            builder.HasIndex(x => new { x.LTenant, x.Id });

            builder.ToTable("Users");

        }
    }
}
