using EMS.Data;
using EMS.Models.Estate;
using System.ComponentModel.DataAnnotations;

public class UniqueResidentPerUnitAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
    {
        var model = (Resident)validationContext.ObjectInstance;
        var db = (ApplicationDbContext)validationContext.GetService(typeof(ApplicationDbContext));

        bool exists = db.Residents.Any(r =>
            r.HouseUnitId == model.HouseUnitId &&
            r.NationalId == model.NationalId &&
            r.Id != model.Id); // allow update of self

        return exists
            ? new ValidationResult("National ID already exists in this unit.")
            : ValidationResult.Success!;
    }
}
