using System.ComponentModel.DataAnnotations;

namespace VetClinicApp.Models
{
    public class Programare
    {
        public int Id { get; set; }

        [DataType(DataType.Date)]
        public DateTime Data { get; set; }

        public string? Diagnostic { get; set; }

        [Display(Name = "Animal")]
        public int AnimalId { get; set; }
        public Animal? Animal { get; set; }

        [Display(Name = "Medic")]
        public int MedicId { get; set; }
        public Medic? Medic { get; set; }

        [Display(Name = "Serviciu")]
        public int ServiciuId { get; set; }
        public Serviciu? Serviciu { get; set; }
    }
}