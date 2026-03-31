using System.ComponentModel.DataAnnotations;

namespace Ilanga.InformationSystem.Domain.Settings
{
    public class JwtSettings
    {
        [Required]
        public string Issuer { get; set; }
        [Required]
        public IEnumerable<string> Audiences { get; set;}
        [Required]
        public string SecretKey { get; set; }
        [Required]
        public int ExpiryMinutes { get; set; }
    }
}
