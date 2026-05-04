using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using FleetApp1.Models.Validators;

namespace FleetApp1.Models
{
    public class Pojazd
    {
        public int Id { get; set; }

        [Display(Name = "Marka")]
        [Required(ErrorMessage = "Podaj markę!")]
        [StringLength(50, ErrorMessage = "Za długa nazwa")]
        public string Marka { get; set; } = default!;

        [Display(Name = "Model")]
        [Required(ErrorMessage = "Podaj model!")]
        [StringLength(50)]
        public string Model { get; set; } = default!;

        [Display(Name = "Typ nadwozia")]
        [Required]
        public string Typ { get; set; } = default!;

        [Display(Name = "Kolor")]
        public string Kolor { get; set; } = default!;

        [Display(Name = "Przebieg (km)")]
        [Range(0, 2000000, ErrorMessage = "Przebieg musi być dodatni")] 
        public int Przebieg { get; set; }

        [SpalanieDlaTypu] 
        [Display(Name = "Spalanie (l/100km)")]
        [Range(0, 100)] 
        public double Spalanie { get; set; }

        [Display(Name = "Rok Produkcji")]
        [RokProdukcji] 
        public int RokProdukcji { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        [Display(Name = "Cena (za dobę)")]
        [CenaAdekwatnaDoRocznika] 
        [Range(0, 10000)] 
        public decimal Cena { get; set; }

        [Display(Name = "W Serwisie")]
        public bool WSerwisie { get; set; }

        [Display(Name = "Firma")]
        public int FirmaId { get; set; }
        
        public virtual Firma Firma { get; set; } = default!;


        public virtual ICollection<Przeglad> Przeglady { get; set; } = new List<Przeglad>();
    }
}