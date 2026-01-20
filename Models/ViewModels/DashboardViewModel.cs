using EMS.Models.Admin;
using EMS.Models.Estate;
using Microsoft.IdentityModel.Tokens;

namespace EMS.Models.ViewModels
{
    public class ResidentDashboardViewModel
    {
        public Resident Resident { get; set; }
        public HouseUnit HouseUnit { get; set; }
        public List<UtilityCharge> PendingPayments { get; set; }
        public List<Visit> RecentVisitors { get; set; }
        public List<Notification> Notifications { get; set; }
    }
}
