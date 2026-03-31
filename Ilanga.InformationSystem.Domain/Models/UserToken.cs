using Ilanga.InformationSystem.Domain.Contracts;
using Microsoft.AspNetCore.Identity;

namespace Ilanga.InformationSystem.Domain.Models
{
    public 
        class UserToken : IdentityUserToken<string>, IDataModel
    {
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset? UpdatedAt { get; set; }
        public DateTimeOffset? DeletedAt { get; set; }
        public bool IsDeleted { get; set; }
        public int SeqNumber { get; set; }
        public string LUserUpdate { get; set; }
    }
}
