using EMS.Models.ViewModels;
using System;
using System.ComponentModel.DataAnnotations;

namespace EMS.Models.Estate
{
    public class PhoneRequiredIfNotChildAttribute : ValidationAttribute
    {
        private readonly string _relationshipPropertyName;

        public PhoneRequiredIfNotChildAttribute(string relationshipPropertyName)
        {
            _relationshipPropertyName = relationshipPropertyName;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var relationshipProperty = validationContext.ObjectType.GetProperty(_relationshipPropertyName);

            if (relationshipProperty == null)
                throw new ArgumentException($"Property '{_relationshipPropertyName}' not found.");

            var relationship = (Relationship)relationshipProperty
                .GetValue(validationContext.ObjectInstance)!;

            // Phone number is REQUIRED only if NOT a Child
            if (relationship != Relationship.Child && string.IsNullOrWhiteSpace(value?.ToString()))
            {
                return new ValidationResult(
                    ErrorMessage ?? "Phone number is required for non-child residents."
                );
            }

            return ValidationResult.Success;
        }
    }
}
