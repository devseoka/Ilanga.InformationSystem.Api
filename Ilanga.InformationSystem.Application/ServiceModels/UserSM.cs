using Microsoft.VisualBasic.FileIO;
using System.Data.Common;

namespace Ilanga.InformationSystem.Application.ServiceModels
{
    public class UserSM : ServiceModelBase
    {
        public string EmailAddress { get; set; }
        public string Manufacturer { get; set; }
        public string FirstName { get; set; }

        public string Surname { get; set; }
        public bool IsTenantAdmin { get; set; }
        public bool IsSuperUser { get; set; }

    }
}
