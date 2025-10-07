using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authentication;

namespace EMS.Models.ViewModels
{
    public class RegisterViewModel
    {
        [Required]
        public string FirstName { get; set; } = null!;
        [Required]
        public string LastName { get; set; } = null!;
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        public string IDNo {  get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Required]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; }
        public string? ReturnUrl { get; set; }
        public IList<AuthenticationScheme>? ExternalLogins { get; set; }

        [Required]
        public string Role { get; set; } // Should be either Admin, EstateManager, or Tenant
        public List<string>? AvailableRoles { get; set; }
    }
}
