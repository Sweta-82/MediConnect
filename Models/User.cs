
using System.ComponentModel.DataAnnotations;

namespace MediConnect.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        public string Role { get; set; } = "User";

        // Account Lockout Security
        public int FailedLoginAttempts { get; set; } = 0;

        public DateTime? LockoutEnd { get; set; }

        // Session Security
        public string SecurityStamp { get; set; } =
            Guid.NewGuid().ToString();
    }
}
