using System.ComponentModel.DataAnnotations;

namespace EMS.Models.ViewModels
{
    public class ForgotPasswordModel
    {
        [Required]
        [EmailAddress]
        [Display(Name = "Registered Email")]
        public string Email { get; set; }
    }
}
