using System.ComponentModel.DataAnnotations;

namespace EMS.Models.ViewModels
    {
        public class PaymentViewModel
        {
        public int Id { get; set; }
        public string TransactionId { get; set; }
            public DateTime PaymentDate { get; set; }
            public decimal Amount { get; set; }
            public string Method { get; set; }
            public string InvoiceNumber { get; set; }
            public string UtilityType { get; set; }
            public bool IsPaid { get; set; }
            public string Category { get; set; }
    }
    }




