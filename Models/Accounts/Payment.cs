using EMS.Models.Accounts;
using Microsoft.EntityFrameworkCore;

namespace EMS.Models.Estate
{
    public class Payment
    {
        public int Id { get; set; }
        public string TransactionId { get; set; }
        public DateTime PaymentDate { get; set; }
        [Precision(18, 4)]
        public decimal Amount { get; set; }
        public string? Method { get; set; } // M-PESA, Bank, etc.

        public int InvoiceId { get; set; }
        public Invoice Invoice { get; set; }
    }
}
