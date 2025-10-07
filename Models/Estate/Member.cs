using EMS.Models.Admin;
using EMS.Models.ViewModels;
using System.ComponentModel.DataAnnotations.Schema;

namespace EMS.Models.Estate
{
    public class Member
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public Relationship Relationship { get; set; } // Spouse, Child, Househelp
        public int Age { get; set; }
        public string NationalId { get; set; }
        public string PhoneNumber { get; set; }
        public int HouseUnitId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = null!;
        [ForeignKey("CreatedBy")]
        public ApplicationUser User { get; set; } = null!;
        public HouseUnit HouseUnit { get; set; }
    }
}
