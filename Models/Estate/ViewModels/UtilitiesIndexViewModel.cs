using EMS.Models.Accounts;
using EMS.Models.Estate;
using EMS.Models.ViewModels;
using System.Collections.Generic;
namespace EMS.Models.ViewModels
{

    public class UtilitiesIndexViewModel
    {
        public List<UtilityCharge>? AdminUtilities { get; set; }
        public List<UtilityInvoiceViewModel>? ResidentUtilities { get; set; }
        public bool IsAdmin { get; set; }
        public bool ShowPayButton { get; set; }
        public string ResidentName { get; set; }
        public string UnitNumber { get; set; }
        public List<EMS.Models.Accounts.Invoice> Invoices { get; set; }
        public int? HighlightId { get; internal set; }
    }
}
