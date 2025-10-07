using EMS.Models.Admin;
using EMS.Models.ViewModels;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EMS.Models.Estate
{
    public class Resident
    {
        public int Id { get; set; }
        [DisplayName("Full Names")]
        public string FullName { get; set; }
        public Relationship Relationship { get; set; } // Head, Spouse, Child, etc.
        [DisplayName("National ID")]
        [UniqueResidentPerUnit]
        public string NationalId { get; set; }
        [DisplayName("Phone Number")]
        public string PhoneNumber { get; set; }        
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        [DisplayName("Date of Birth")]
        [NotFutureDate(ErrorMessage = "Date of Birth cannot be in the future.")]
        public DateTime? DateOfBirth { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsPrincipal { get; set; } = false; // Head or Leasee
        public int? GroupId { get; set; } // Link dependents to principal
        public int HouseUnitId { get; set; }
        public HouseUnit? HouseUnit { get; set; }
        public string? CreatedBy { get; set; }
        [ForeignKey("CreatedBy")]
        public ApplicationUser? User { get; set; }
    }
}
