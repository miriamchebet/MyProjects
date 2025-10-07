using EMS.Models.Admin;
using EMS.Models.ViewModels;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EMS.Models.Estate
{
    public class Vehicle
    {
        public int Id { get; set; }
        [Required]
        public string RegistrationNumber { get; set; }
        public string? Make { get; set; }
        public string? Model { get; set; }
        public string? Color { get; set; }
        public DateTime RegisteredDate { get; set; } = DateTime.UtcNow;

        public bool IsActive { get; set; } = true;

        // Relationships
        public int HouseUnitId { get; set; }
        public HouseUnit HouseUnit { get; set; }
        public int? OwnerResidentId { get; set; } // optional
        public Resident? OwnerResident { get; set; }
        public string? CreatedBy { get; set; }
        [ForeignKey("CreatedBy")]
        public ApplicationUser? User { get; set; }
    }

}
