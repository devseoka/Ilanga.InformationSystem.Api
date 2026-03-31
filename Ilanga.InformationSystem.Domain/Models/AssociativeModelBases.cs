using Ilanga.InformationSystem.Domain.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ilanga.InformationSystem.Domain.Models
{
    public class AssociativeModelBase : IDataModel, ITenantModel
    {
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset? UpdatedAt { get; set; }
        public DateTimeOffset? DeletedAt { get; set; }
        public bool IsDeleted { get; set; }
        public int SeqNumber { get; set; }
        public string LUserUpdate { get; set; }
        public string LTenant { get; set; }
    }
}
