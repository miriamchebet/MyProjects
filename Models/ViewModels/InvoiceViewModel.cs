namespace EMS.Models.ViewModels
{
    public class InvoiceViewModel
    {
        public int Id { get; set; }
        public string InvoiceNumber { get; set; }
        public bool IsOverdue => !IsPaid && DueDate < DateTime.UtcNow;
        public string Category { get; set; }
        public string UnitNumber { get; set; }
        public decimal Amount { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime DueDate { get; set; }
        public bool IsPaid { get; set; }
    }
}
