using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ilanga.InformationSystem.Infrastructure.Data.Configurations
{
    internal class TransactionConfiguration  : DataModelBaseConfiguration<Transaction>
    {
        public new void Configure(EntityTypeBuilder<Transaction> builder)
        {
            base.Configure(builder);
            
            builder
                .HasKey(x => x.Id);

            builder
                .Property(x => x.Id)
                .ValueGeneratedOnAdd()
                .HasMaxLength(DbColumnLengths.Guid)
                .IsRequired();
            builder.Property(x => x.Description)
                .HasMaxLength(DbColumnLengths.Long)
                .IsRequired(false);
            builder.Property(x => x.LUser)
                .HasMaxLength(DbColumnLengths.Guid)
                .IsRequired();
            builder.Property(x => x.Status)
                .HasMaxLength(DbColumnLengths.Short);

            builder.Property(x => x.Type)
                .HasMaxLength(DbColumnLengths.Short);

            builder.ToTable("Transactions");
        }
    }
}
