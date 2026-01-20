using System.ComponentModel.DataAnnotations;

namespace EMS.Models.ViewModels
{
    public class Nnums
    {
    }
    public enum PayableCategory
    {
        Salary,
        Casual,
        Electricity,
        Water,
        Maintenance,
        Other
    }

    public enum OwnershipType
    {
        [Display(Name = "Personally Owned")]
        Owned,
        [Display(Name = "Rented")]
        Rented,
        [Display(Name = "Leased")]
        Leased
    }
    public enum OwnerType
    {
        Primary, 
        Co_Owner, 
        Trustee
    }

    public enum NotificationType
    {
        Alert,
        Finance,
        Event
    }

    public enum Relationship
    {
        Head, 
        Spouse, 
        Child,
        HouseKeeper,
        Principal
    }

    public enum AlertType
    {
        Success,
        Info,
        Warning,
        Danger,
        Error
    }
    public enum VisitStatus
    {
        Pending, 
        Approved, 
        CheckedIn, 
        CheckedOut
    }
    public enum VehicleCategory
    {
        Resident, 
        Staff, 
        Visitor
    }

}
