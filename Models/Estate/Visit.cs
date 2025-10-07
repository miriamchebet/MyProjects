using EMS.Models.Admin;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EMS.Models.Estate
{
    public class Visit
    {
        public int Id { get; set; }
        [DisplayName("Visitor Name")]
        public string VisitorName { get; set; }
        [DisplayName("National Id")]
        public string NationalId { get; set; }
        [DisplayName("Phone Number")]
        public string PhoneNumber { get; set; }
        [DisplayName("Vehicle Registration No")]
        public string? VehicleRegistrationNo { get; set; } // Optional
        [DisplayName("Reason for Visit")]
        public string ReasonForVisit { get; set; }         // ✅ Required
        [DisplayName("Time In")]
        [NotFutureDate(ErrorMessage = "Time In cannot be in the future.")]
        public DateTime? TimeIn { get; set; } = DateTime.UtcNow;
        [DisplayName("Time Out")]
        [NotFutureDate(ErrorMessage = "Time Out cannot be in the future.")]
        public DateTime? TimeOut { get; set; }
        [DisplayName("House Number")]
        public int? HouseUnitId { get; set; } = null!;
        public HouseUnit? HouseUnit { get; set; } = null!;
        [DisplayName("Visited Person")]
        public int? VisitedResidentId { get; set; }
        public Resident? VisitedResident { get; set; }
        public string? CreatedBy { get; set; }
        [ForeignKey("CreatedBy")]
        public ApplicationUser? User { get; set; }
    }
}
