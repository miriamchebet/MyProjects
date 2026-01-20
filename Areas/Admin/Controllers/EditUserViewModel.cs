
namespace EMS.Areas.Admin.Controllers.EMS.Areas.Admin.Controllers
{
    public class EditUserViewModel
    {
        public string Id { get; internal set; }
        public string FirstName { get; internal set; }
        public string LastName { get; internal set; }
        public string? Email { get; internal set; }
        public string? NewRole { get; internal set; }
        public string? CurrentRole { get; internal set; }
        public List<string?> AvailableRoles { get; internal set; }
    }
}