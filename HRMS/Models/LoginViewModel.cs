using System.ComponentModel.DataAnnotations;

namespace HRMS.Models
{
    // LoginViewModel.cs
    public class LoginViewModel
    {
        [Required]
        [Display(Name = "Email Address / User Name")]
        public string EmailOrUsername { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        public bool RememberMe { get; set; }
    }
}
