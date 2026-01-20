namespace EMS.Models.ViewModels
{
    public class EditUserViewModel
    {
        public string Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string NewRole { get; set; }
        public List<string> AvailableRoles { get; set; }
        public string? CurrentRole { get; internal set; }
    }
}
