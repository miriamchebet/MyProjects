using EMS.Models.ViewModels;
using System;
using System.ComponentModel.DataAnnotations;

namespace EMS.Models.Estate
{
    public class NationalIdRequiredIfNotChildAttribute : ValidationAttribute
    {
        private readonly string _relationshipPropertyName;

        public NationalIdRequiredIfNotChildAttribute(string relationshipPropertyName)
        {
            _relationshipPropertyName = relationshipPropertyName;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var relationshipProperty = validationContext.ObjectType.GetProperty(_relationshipPropertyName);

            if (relationshipProperty == null)
                throw new ArgumentException($"Property '{_relationshipPropertyName}' not found.");

            var relationship = (Relationship)relationshipProperty.GetValue(validationContext.ObjectInstance)!;

            // National ID is REQUIRED only if NOT a Child
            if (relationship != Relationship.Child && string.IsNullOrWhiteSpace(value?.ToString()))
            {
                return new ValidationResult(
                    ErrorMessage ?? "National ID is required for non-child residents."
                );
            }

            return ValidationResult.Success;
        }
    }
}
