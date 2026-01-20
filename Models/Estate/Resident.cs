using EMS.Models.Admin;
using EMS.Models.ViewModels;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EMS.Models.Estate
{
    public class Resident
    {
        internal readonly string? ApplicationUserId;

        public int Id { get; set; }
        [DisplayName("Full Names")]
        public string FullName { get; set; }
        public Relationship Relationship { get; set; } // Head, Spouse, Child, etc.
        [DisplayName("National ID")]
        [UniqueResidentPerUnit]
        [NationalIdRequiredIfNotChild("Relationship", ErrorMessage = "National ID is required unless the resident is a Child.")]

        public string? NationalId { get; set; }
        [DisplayName("Phone Number")]
        [PhoneRequiredIfNotChild(
            "Relationship",
            ErrorMessage = "Phone number is required unless the resident is a Child.")]
        public string? PhoneNumber { get; set; }        
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        [DisplayName("Date of Birth")]
        [NotFutureDate(ErrorMessage = "Date of Birth cannot be in the future.")]
        public DateTime? DateOfBirth { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsPrincipal { get; set; } = false; // Head or Leasee
        public int? GroupId { get; set; } // Link dependents to principal
        [ForeignKey(nameof(HouseUnit))]
        public int HouseUnitId { get; set; }
        public HouseUnit? HouseUnit { get; set; }
        public string? CreatedBy { get; set; }
        [ForeignKey("CreatedBy")]
        public ApplicationUser? User { get; set; }
       // public string? Email { get; internal set; }
    }
}
