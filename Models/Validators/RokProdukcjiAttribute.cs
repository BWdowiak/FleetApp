using System;
using System.ComponentModel.DataAnnotations;

namespace FleetApp1.Models
{
    public class RokProdukcjiAttribute : ValidationAttribute
    {

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is int rok)
            {
                int obecnyRok = DateTime.Now.Year;
                
                if (rok > obecnyRok + 1)
                {
                    return new ValidationResult("Rok produkcji nie może być z dalekiej przyszłości.");
                }

                if (rok < 1900)
                {
                    return new ValidationResult("To muzeum, a nie wypożyczalnia. Auto jest za stare.");
                }
            }

            return ValidationResult.Success;
        }
    }
}