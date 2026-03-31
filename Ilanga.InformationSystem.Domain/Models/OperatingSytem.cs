using Ilanga.InformationSystem.Domain.Contracts;

namespace Ilanga.InformationSystem.Domain.Models
{
    public class OperatingSystem : DataModelBase
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public ICollection<Product> Products { get; set; }
        public ICollection<Version> Versions { get; set; }
    }
}
