using EMS.Models.Estate;

namespace EMS.Areas.Estate.Controllers
{
    internal class ResidentUtilitiesViewModel
    {
        public Resident Resident { get; set; }
        public List<UtilityCharge> Utilities { get; set; }
        public bool CanPay { get; set; }
    }
}