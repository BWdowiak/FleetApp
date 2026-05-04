using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FleetApp1.Models
{
    public class Przeglad
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Data jest wymagana")]
        [Display(Name = "Data Przeglądu")]
        [DataType(DataType.Date)]
        public DateTime DataPrzegladu { get; set; }

        [Required]
        [StringLength(200, ErrorMessage = "Opis jest za długi")]
        [Display(Name = "Opis naprawy/serwisu")]
        public string Opis { get; set; } = default!;

        [Range(0, 50000)]
        [Column(TypeName = "decimal(18, 2)")]
        [Display(Name = "Koszt serwisu")]
        public decimal Koszt { get; set; }

        [Display(Name = "Pojazd")]
        public int PojazdId { get; set; }

        [ForeignKey("PojazdId")]
        public virtual Pojazd Pojazd { get; set; } = default!;
    }
}