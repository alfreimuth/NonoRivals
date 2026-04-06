using System.ComponentModel.DataAnnotations;

namespace NonoRivals.API.Models
{
    public class AuthenticateRequest
    {
        [Required]
        public string PlayerId { get; set; }

        [Required]
        public string Password { get; set; }
    }
}
