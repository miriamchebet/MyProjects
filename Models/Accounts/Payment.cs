namespace EMS.Models.Accounts
{
    public class Payment
    {
        public int Id { get; set; }
        public string TransactionId { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal Amount { get; set; }
        public string Method { get; set; } // M-PESA, Bank, etc.

        public int InvoiceId { get; set; }
        public Invoice Invoice { get; set; }
    }
}
