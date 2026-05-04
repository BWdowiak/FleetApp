using System.ComponentModel.DataAnnotations;

namespace FleetApp1.Models
{
    public class Firma
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Nazwa firmy jest wymagana")]
        [Display(Name = "Nazwa Firmy")]
        [StringLength(100, MinimumLength = 3)]
        public string Nazwa { get; set; } = default!;
        public string NIP { get; set; } = default!;

        
        public virtual ICollection<Pojazd> Pojazdy { get; set; } = new List<Pojazd>();
    }
}