using Ilanga.InformationSystem.Domain.Contracts;
using Ilanga.InformationSystem.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ilanga.InformationSystem.Domain.Models
{
    public class Transaction : DataModelBase, ITenantModel
    {
        public string Description  { get; set; }
        public ETransactionType Type { get; set; }
        public ETransactionStatus Status { get; set; }
        public string LUser { get; set; }
        public string LTenant { get; set; }
    }
}
