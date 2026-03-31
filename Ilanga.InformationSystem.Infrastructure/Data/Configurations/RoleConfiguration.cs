using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ilanga.InformationSystem.Infrastructure.Data.Configurations
{
    internal class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedOnAdd()
                .HasMaxLength(DbColumnLengths.Guid);

            builder
                .Property(x => x.Name)
                .HasMaxLength(DbColumnLengths.Short)
                .IsRequired();
            builder
                .Property(x => x.NormalizedName)
                .HasMaxLength(DbColumnLengths.Short)
                .IsRequired();

            builder
                .HasIndex(x => x.NormalizedName)
                .IsUnique();

            builder.ToTable("Roles");

        }
        private static List<Role> GetRoles(IEnumerable<string> names) {
            if(!names.Any())
                return [];

            var roles = new List<Role>();
            foreach (var name in names) { 
                roles.Add(new Role { Id = Guid.NewGuid().ToString(),  Name = name, NormalizedName = name.ToUpper() });
            }
            return roles;
        }
    }
}
