using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EMS.Models.Estate
{  
    public class Bills
    {
        public int Id { get; set; }

        [Required]
        public int ResidentId { get; set; }
        public Resident Resident { get; set; }

        [Required]
        public string Type { get; set; } // Rent, Electricity, Water, Garbage, Others

        [Required]
        public decimal Amount { get; set; }

        public string? Description { get; set; }

        [Required]
        public DateTime DueDate { get; set; }

        public string Status { get; set; } = "Pending";  // Pending / Paid

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? PaidAt { get; set; }
    }
}
