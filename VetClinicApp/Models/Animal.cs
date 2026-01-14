using System.ComponentModel.DataAnnotations;

namespace VetClinicApp.Models
{
    public class Animal
    {
        public int Id { get; set; }

        [Required]
        public string Nume { get; set; }
        public string Specie { get; set; }
        public int Varsta { get; set; }

        [Display(Name = "Proprietar")]
        public int ProprietarId { get; set; }
        public Proprietar? Proprietar { get; set; }

        public ICollection<Programare>? Programari { get; set; }
    }
}