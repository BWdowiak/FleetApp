using System;
using System.ComponentModel.DataAnnotations;
using FleetApp1.Models; // Potrzebne, żeby widzieć klasę Pojazd

namespace FleetApp1.Models.Validators
{
    public class CenaAdekwatnaDoRocznikaAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            // Pobieramy wartość pola (Cena)
            if (value == null) return ValidationResult.Success;
            decimal cena = (decimal)value;

            // Pobieramy cały obiekt (Pojazd), żeby sprawdzić rok
            var pojazd = (Pojazd)validationContext.ObjectInstance;

            if (pojazd.RokProdukcji >= DateTime.Now.Year - 3)
            {
                if (cena < 500)
                {
                    return new ValidationResult($"Nowe auto (rocznik {pojazd.RokProdukcji}) nie może być tak tanie! Minimum 500 zł.");
                }
            }

            return ValidationResult.Success;
        }
    }
}