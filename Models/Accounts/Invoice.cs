using EMS.Models.Estate;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace EMS.Models.Accounts
{
    public class Invoice
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Invoice Number")]
        public string InvoiceNumber { get; set; } = null!;

        [Required]
        [Display(Name = "House Unit")]
        public int HouseUnitId { get; set; }
        public HouseUnit? HouseUnit { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Issue Date")]
        public DateTime IssueDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Due Date")]
        public DateTime DueDate { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero.")]
        [Display(Name = "Amount (Ksh)")]
        [Precision(18, 4)]
        public decimal Amount { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Category (e.g., Water, Service Charge)")]
        public string Category { get; set; }

        [Display(Name = "Is Paid?")]
        public bool IsPaid { get; set; } = false;
        
        public ICollection<Payment>? Payments { get; set; }
        public ICollection<UtilityCharge> UtilityCharges { get; set; }
          = new List<UtilityCharge>();


        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

    }
}
