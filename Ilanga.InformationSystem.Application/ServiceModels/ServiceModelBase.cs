using System.ComponentModel;

namespace Ilanga.InformationSystem.Application.ServiceModels
{
    public class ServiceModelBase
    {
        public string Id { get; set; }
        public DateTimeOffset DateCreated { get; set; }
        public DateTimeOffset? LastUpdated { get; set; }
        public string LastUpdatedBy { get; set; }
        [DefaultValue(false)]
        public bool IsDeleted { get; set; }
        public string TenantId { get; set; }
    }
}
