using System;
using System.ComponentModel.DataAnnotations;

public class NotFutureDateAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        if (value is DateTime dateValue)
        {
            return dateValue <= DateTime.UtcNow;
        }
        return true; // Let [Required] handle null if necessary
    }
}