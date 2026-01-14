namespace VetClinicApp.Models
{
    public class Medic
    {
        public int Id { get; set; }
        public string Nume { get; set; }
        public string Specializare { get; set; }

        public ICollection<Programare>? Programari { get; set; }
    }
}