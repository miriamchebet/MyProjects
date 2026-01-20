using System.ComponentModel.DataAnnotations;

namespace EMS.Models.ViewModels
{
    public class EnterPaymentCodeViewModel
    {
        public int UtilityChargeId { get; set; }
        public decimal Amount { get; set; }
        public string Method { get; set; }

        [Required]
        [Display(Name = "Transaction Code")]
        public string TransactionId { get; set; }
    }
}
