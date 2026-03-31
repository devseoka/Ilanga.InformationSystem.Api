namespace Ilanga.InformationSystem.Infrastructure.Data.Configurations
{
    internal abstract class AssociativeModelBaseConfiguration<T>
        : IEntityTypeConfiguration<T>
        where T : AssociativeModelBase
    {
        public virtual void Configure(EntityTypeBuilder<T> builder)
        {
            builder
                .Property(x => x.IsDeleted)
                .HasDefaultValue(false)
                .IsRequired();

            builder
                .Property(x => x.CreatedAt)
                .ValueGeneratedOnAdd()
                .IsRequired();

            builder
                .Property(x => x.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .IsRequired(false);

            builder
                .Property(x => x.LUserUpdate)
                .IsRequired(false);

            builder
                .Property(x => x.LTenant)
                .IsRequired();

            builder
                .Property(x => x.SeqNumber)
                .HasDefaultValue(0)
                .IsRequired();

            builder.HasIndex(x => x.LTenant);
        }
    }
}