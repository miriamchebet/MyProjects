using EMS.Models.Admin;
using EMS.Models.Estate;
using Microsoft.IdentityModel.Tokens;

namespace EMS.Models.ViewModels
{
    public class UtilityInvoiceViewModel
    {
        public int UtilityId { get; set; }
        public string UtilityType { get; set; }
        public decimal Amount { get; set; }
        public DateTime DueDate { get; set; }
        public bool IsOverdue => DateTime.UtcNow.Date > DueDate.Date;
    }

}
