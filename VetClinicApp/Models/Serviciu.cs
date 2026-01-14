using System.ComponentModel.DataAnnotations;

namespace VetClinicApp.Models
{
    public class Serviciu
    {
        public int Id { get; set; }

        [Display(Name = "Denumire")]
        public string NumeServiciu { get; set; }
        public decimal Pret { get; set; }

        public ICollection<Programare>? Programari { get; set; }
    }
}