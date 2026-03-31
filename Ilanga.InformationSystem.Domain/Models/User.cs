
using Ilanga.InformationSystem.Domain.Contracts;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ilanga.InformationSystem.Domain.Models
{
    public class User : IdentityUser<string>, IDataModel, ITenantModel
    {
        public string Name { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset? UpdatedAt { get; set; }
        public DateTimeOffset? DeletedAt { get; set; }
        public bool IsDeleted { get; set; }
        public int SeqNumber { get; set; }
        public string LManufacture { get; set; }
        public string LUserUpdate { get; set; }
        public string LTenant { get; set; }
        [NotMapped]
        public ICollection<Transaction> Transactions { get; set; }
    }
}
