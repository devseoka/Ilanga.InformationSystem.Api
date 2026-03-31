using Ilanga.InformationSystem.Domain.Contracts;

namespace Ilanga.InformationSystem.Domain.Models
{
    public class Version : DataModelBase
    {
        public string Name { get; set; }
        public string LOperatingSystem { get; set; }
        public DateTimeOffset ReleaseDate { get; set; }
    }
}
