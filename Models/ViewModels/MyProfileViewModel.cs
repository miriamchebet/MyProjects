using EMS.Models.Accounts;
using EMS.Models.Estate;
using System.Collections.Generic;

namespace EMS.Models.ViewModels
{
    public class MyProfileViewModel
    {
        public Resident Resident { get; set; }
        public HouseUnit HouseUnit { get; set; }
        public IEnumerable<Resident> OtherResidents { get; set; }
        public IEnumerable<Visit> RecentVisits { get; set; }
        public IEnumerable<Invoice> UnpaidInvoices { get; set; }
        public List<UtilityCharge> Utilities { get; internal set; }
        public List<Payment> Payments { get; internal set; }
    }
}
