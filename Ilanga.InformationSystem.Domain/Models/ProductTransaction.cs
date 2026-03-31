using Ilanga.InformationSystem.Domain.Contracts;

namespace Ilanga.InformationSystem.Domain.Models
{
    public class ProductTransaction : AssociativeModelBase
    {
        public string LProduct { get; set; }
        public string LTransaction { get; set; }
        public double Amount { get; set; }
        public double UnitPrice { get; set; }
        public int Quantity { get; set; }
    }
}
