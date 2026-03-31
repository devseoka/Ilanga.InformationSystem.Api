namespace Ilanga.InformationSystem.Infrastructure.Data.Configurations
{
    internal class ManufacturerConfiguration : IEntityTypeConfiguration<Manufacture>
    {
        public void Configure(EntityTypeBuilder<Manufacture> builder){
           

            builder.HasKey(x => x.Id);
            builder
                .Property(x => x.Id)
                .HasMaxLength(DbColumnLengths.Guid)
                .ValueGeneratedOnAdd()
                .IsRequired();

            builder
                .Property(x => x.Name)
                .HasMaxLength(DbColumnLengths.Medium)
                .IsRequired();
            builder
                .HasIndex(x => x.Name)
                .IsUnique();

            builder
                .Property(x => x.NumberOfEmployees)
                .HasMaxLength(DbColumnLengths.MediumShort)
                .IsRequired();
            builder
                .Property(x => x.RegistrationNumber)
                .HasMaxLength(DbColumnLengths.MediumShort)
                .IsRequired();

            builder
                .HasMany(x => x.Products)
                .WithOne()
                .HasForeignKey(x => x.LTenant)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasMany(x => x.Products)
                .WithOne()
                .HasForeignKey(x => x.LTenant)
                .IsRequired()
    .            OnDelete(DeleteBehavior.Cascade);

            builder
                .HasMany(x => x.Users)
                .WithOne()
                .HasForeignKey(x => x.LTenant)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
            builder
               .HasMany(x => x.Transactions)
               .WithOne()
               .HasForeignKey(x => x.LTenant)
               .IsRequired()
               .OnDelete(DeleteBehavior.Cascade);
            builder
               .HasMany(x => x.ProductTransactions)
               .WithOne()
               .HasForeignKey(x => x.LTenant)
               .IsRequired()
               .OnDelete(DeleteBehavior.Cascade);


            builder.ToTable("Manufactures");

        }
    }
}
