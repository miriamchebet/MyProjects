using System.ComponentModel.DataAnnotations;

namespace EMS.Models.ViewModels
{
    public class DashboardViewModel
    {
        public int UnitsCount { get; set; }
        //public int EmployeesCount { get; set; }
        public int ResidentsCount { get; set; }
        public int VehiclesCount { get; set; }
        public int InvoicesCount { get; set; }
        public int UtilityCharges { get; set; }
        public decimal PaymentsThisMonth { get; set; }
        public decimal MonthlyRentTotal { get; set; }
    }
}


