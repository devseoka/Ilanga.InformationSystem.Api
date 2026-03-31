namespace Ilanga.InformationSystem.Infrastructure.Data.Configurations
{
    internal sealed class ProductTransactionConfiguration
        : AssociativeModelBaseConfiguration<ProductTransaction>
    {
        public override void Configure(EntityTypeBuilder<ProductTransaction> builder)
        {
            base.Configure(builder);

            builder.HasKey(x => new { x.LProduct, x.LTransaction });

            builder
                .Property(x => x.Quantity)
                .HasMaxLength(DbColumnLengths.Medium)
                .IsRequired();

            builder
                .Property(x => x.Amount)
                .HasMaxLength(DbColumnLengths.Medium)
                .IsRequired();


            builder.ToTable("CatalogTransactions");
        }
    }
}