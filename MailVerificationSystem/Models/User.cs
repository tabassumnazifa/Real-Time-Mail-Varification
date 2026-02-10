using System.ComponentModel.DataAnnotations;

namespace MailVerificationSystem.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        public bool IsVerified { get; set; } = false;

        public string? VerificationToken { get; set; }
    }
}
