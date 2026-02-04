// ForgotPasswordViewModel.cs
using System.ComponentModel.DataAnnotations;


namespace HRMS.Models
{
    public class ForgotPasswordViewModel
    {
        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }
    }
}