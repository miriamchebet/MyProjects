using EMS.Models.Estate;

namespace EMS.Models.Accounts
{
    public class Invoice
    {
        public int Id { get; set; }
        public string InvoiceNumber { get; set; }
        public int HouseUnitId { get; set; }
        public HouseUnit HouseUnit { get; set; }

        public DateTime IssueDate { get; set; }
        public DateTime DueDate { get; set; }
        public decimal Amount { get; set; }
        public string Category { get; set; } // Water, Service Charge, Sticker, etc.
        public bool IsPaid { get; set; }
        public ICollection<Payment> Payments { get; set; }
    }
}
