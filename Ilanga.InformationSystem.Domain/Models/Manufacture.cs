using Ilanga.InformationSystem.Domain.Contracts;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ilanga.InformationSystem.Domain.Models
{
    public class Manufacture : DataModelBase
    {
        public string Name { get; set; }
        public int NumberOfEmployees { get; set; }
        public string RegistrationNumber { get; set; }

        [NotMapped]
        public ICollection<Product> Products { get; set; }
        [NotMapped]
        public ICollection<Version> Versions { get; set; }
        [NotMapped]
        public ICollection<User> Users { get; set; }
        [NotMapped]
        public ICollection<OperatingSystem> OperatingSystems { get; set; }
        [NotMapped]
        public ICollection<Transaction> Transactions { get; set; }
        [NotMapped]
        public ICollection<ProductTransaction> ProductTransactions { get; set; }

    }
    
}
