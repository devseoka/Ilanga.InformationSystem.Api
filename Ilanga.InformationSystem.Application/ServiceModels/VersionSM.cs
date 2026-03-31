namespace Ilanga.InformationSystem.Application.ServiceModels
{
    public class VersionSM : ServiceModelBase
    {
        public string Name { get; set; }
        public string OperatingSystemId { get; set; }
        public DateTimeOffset ReleaseDate { get; set; }
    }
}
