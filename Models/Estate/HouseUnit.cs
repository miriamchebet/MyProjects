using EMS.Models.Admin;
using EMS.Models.ViewModels;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EMS.Models.Estate
{
    public class HouseUnit
    {
        public int Id { get; set; }
        public string UnitNumber { get; set; }
        [ForeignKey(nameof(Block))]
        public int BlockId { get; set; } = 1;
        //public string Block { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        [ForeignKey(nameof(AppUser))]
        public string? CreatedBy { get; set; }

        [Precision(18, 2)]
        public decimal MonthlyRent { get; set; }
        public ApplicationUser? AppUser { get; set; }
        public int? PrincipalResidentId { get; set; }
        public Resident? PrincipalResident { get; set; }
        public ICollection<Ownership>? Owners { get; set; }
        public ICollection<Resident>? Residents { get; set; }
        public ICollection<Member>? Members { get; set; }
        public ICollection<Vehicle>? Vehicles { get; set; }
        public Block? Blocks { get; set; }

    }
}
