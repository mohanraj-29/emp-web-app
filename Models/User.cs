using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Emp_Web_App.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string Username { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public string UserRole { get; set; } = string.Empty;

        public string EmpId { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string ContactNumber { get; set; } = string.Empty;

        public string Project { get; set; } = string.Empty;

        [NotMapped] // This ensures the property is not persisted in the database
        [Required]
        public string Password { get; set; } = string.Empty; // Add this line
    }
}
