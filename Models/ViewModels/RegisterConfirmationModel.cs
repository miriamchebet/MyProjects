namespace EMS.Models.ViewModels
{
    public class RegisterConfirmationModel
    {
        public string Email { get; set; }
        public bool EmailConfirmed { get; set; }
        public string ReturnUrl { get; set; }
        public bool DisplayConfirmAccountLink { get; set; }
        public string EmailConfirmationUrl { get; set; }
    }
}
