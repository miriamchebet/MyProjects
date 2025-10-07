using EMS.Models.Admin;
using EMS.Models.ViewModels;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EMS.Models.Estate
{
    public class HouseUnit
    {
        public int Id { get; set; }
        public string UnitNumber { get; set; }
        public string Block { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        [ForeignKey(nameof(AppUser))]
        public string? CreatedBy { get; set; }
        public ApplicationUser? AppUser { get; set; }
        public int? PrincipalResidentId { get; set; }
        public Resident? PrincipalResident { get; set; }
        public ICollection<Ownership>? Owners { get; set; }
        public ICollection<Resident>? Residents { get; set; }
        public ICollection<Member>? Members { get; set; }
        public ICollection<Vehicle>? Vehicles { get; set; }
    }
}
