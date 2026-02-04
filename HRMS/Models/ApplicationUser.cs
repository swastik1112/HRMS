// Models/ApplicationUser.cs
using System.ComponentModel.DataAnnotations;

namespace HRMS.Models
{
    public class ApplicationUser
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;  // store hashed password

        [MaxLength(200)]
        public string CompanyName { get; set; } = string.Empty;

        [Phone]
        public string PhoneNumber { get; set; } = string.Empty;

        public string EmployeeCount { get; set; } = string.Empty;
        public string Industry { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
    }
}