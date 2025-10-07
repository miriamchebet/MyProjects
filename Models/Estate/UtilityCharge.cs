using System;
using System.ComponentModel.DataAnnotations;

namespace EMS.Models.Estate
{
    public class UtilityCharge
    {
        public int Id { get; set; }

        [Required]
        public string Type { get; set; } // e.g., Electricity, Water
        [Required]
        public int HouseUnitId { get; set; }

        [DataType(DataType.Currency)]
        public decimal Amount { get; set; }

        public DateTime BillingDate { get; set; }
    }
}