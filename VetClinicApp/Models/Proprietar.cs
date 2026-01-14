using System.ComponentModel.DataAnnotations;

namespace VetClinicApp.Models
{
    public class Proprietar
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Numele este obligatoriu.")]
        public string Nume { get; set; }

        public string Prenume { get; set; }
        
        [Required(ErrorMessage = "Email-ul este obligatoriu.")] 
        [EmailAddress(ErrorMessage = "Adresa de email nu este validă.")]
        public string Email { get; set; }

        [RegularExpression(@"^0[0-9]{9}$", ErrorMessage = "Numărul de telefon trebuie să înceapă cu 0 și să conțină 10 cifre.")]
        [MaxLength(10)]
        public string Telefon { get; set; }

        public ICollection<Animal>? Animale { get; set; }

        [Display(Name = "Proprietar")]
        public string NumeComplet
        {
            get
            {
                return Nume + " " + Prenume;
            }
        }
    }
}