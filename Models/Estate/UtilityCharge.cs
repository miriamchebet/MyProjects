using EMS.Models.Accounts;
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;

namespace EMS.Models.Estate
{
    public class UtilityCharge
    {

        public int Id { get; set; }

        [Required]
        [RegularExpression("^(?!Rent$).*$", ErrorMessage = "Rent cannot be added manually.")]
        public string Type { get; set; } // e.g., Electricity, Water
        [Required]
        public int HouseUnitId { get; set; }

        [DataType(DataType.Currency)]
        [Precision(18, 4)]
        public decimal Amount { get; set; }
        [Display(Name = "Description")]
        [StringLength(500)]
        public string? Description { get; set; }
        public bool IsPaid { get; set; } = false;
        public int? InvoiceId { get; set; }
        public Invoice? Invoice { get; set; }
        public DateTime BillingDate { get; set; }
        public HouseUnit? HouseUnit { get; set; }
    }
}