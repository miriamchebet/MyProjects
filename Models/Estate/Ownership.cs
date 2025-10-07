using EMS.Models.Admin;
using EMS.Models.ViewModels;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EMS.Models.Estate
{
    public class Ownership
    {
        [Key]
        public int Id { get; set; }
        [DisplayName("Owner")]
        public int HomeownerId { get; set; }
        [DisplayName("Unit Number")]
        public int HouseUnitId { get; set; }
        [DisplayName("Created Date")]
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public string? CreatedBy { get; set; } = null!;
        [ForeignKey("CreatedBy")]
        public ApplicationUser? User { get; set; } = null!;
        [DisplayName("Unit Number")]
        public HouseUnit? HouseUnit { get; set; }
        [DisplayName("Owner")]
        public Homeowner? Homeowner { get; set; }
        [DisplayName("Owner Type")]
        public OwnerType OwnershipType { get; set; } // e.g., Primary, Co-owner, Trustee
        [Range(0, 100, ErrorMessage = "Ownership percentage must be between 0 and 100.")]
        [DisplayName("Ownership %")]
        public decimal OwnershipPercentage { get; set; } // Optional: 50.0, 25.0 etc.
        public bool IsOccupant { get; set; } = true;
        public ICollection<OwnershipDocument>? Documents { get; set; }
    }
}
