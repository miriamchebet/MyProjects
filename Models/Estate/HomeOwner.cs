using EMS.Models.Admin;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EMS.Models.Estate
{
    public class Homeowner
    {
        public int Id { get; set; }
        [Required]
        public string FullName { get; set; } = null!;
        [Required]
        public string NationalId { get; set; } = null!;
        [Required]
        public string PhoneNumber { get; set; } = null!;
        [EmailAddress]
        [Required]
        public string Email { get; set; } = null!;
        public DateTime? DateOfBirth { get; set; } // Nullable for adults if unknown
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;       
        public string? CreatedBy { get; set; }
        [ForeignKey("CreatedBy")]
        public ApplicationUser? AppUser { get; set; }
        public ICollection<Ownership>? OwnedUnits { get; set; }
    }
}
