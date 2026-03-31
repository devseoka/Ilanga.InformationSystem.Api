using Ilanga.InformationSystem.Domain.Contracts;

namespace Ilanga.InformationSystem.Domain.Models
{
    public class Product : DataModelBase, ITenantModel
    {
        public string Name { get; set; }
        public DateTimeOffset ReleaseDate { get; set; }
        public string LOperatingSystem { get; set; }
        public string LTenant { get; set; }
    }
}
