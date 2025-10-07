using EMS.Models.ViewModels;

namespace EMS.Models.Accounts
{
    public class Payable
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public PayableCategory Category { get; set; } // Enum
        public decimal Amount { get; set; }
        public DateTime DueDate { get; set; }
        public bool IsPaid { get; set; }
        public int? EmployeeId { get; set; } // Link if it's a salary
        public Employee Employee { get; set; }
    }

}
