using System.ComponentModel.DataAnnotations;
using FleetApp1.Models; // Potrzebne, żeby widzieć klasę Pojazd

namespace FleetApp1.Models.Validators
{
    public class SpalanieDlaTypuAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null) return ValidationResult.Success;
            double spalanie = (double)value;
            
            var pojazd = (Pojazd)validationContext.ObjectInstance;

            // Logika: SUV nie może palić mało, Sportowy też nie
            if (pojazd.Typ == "SUV" && spalanie < 5.0)
            {
                return new ValidationResult("SUV to duże auto, niemożliwe żeby palił poniżej 5 litrów!");
            }

            if (pojazd.Typ == "Sportowy" && spalanie < 8.0)
            {
                return new ValidationResult("Auto sportowe musi palić więcej niż 8 litrów.");
            }

            return ValidationResult.Success;
        }
    }
}