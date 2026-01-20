using System.ComponentModel.DataAnnotations;

namespace EMS.Models.ViewModels
{
    public class InvoicePdfViewModel
    {
        public string ResidentName { get; set; }
        public string UnitNumber { get; set; }
        public DateTime IssueDate { get; set; }
        public List<InvoicePdfItem> Items { get; set; } = new();
        public decimal TotalAmount => Items.Sum(i => i.Amount);
    }

    public class InvoicePdfItem
    {
        public string Name { get; set; }
        public decimal Amount { get; set; }
    }
}

