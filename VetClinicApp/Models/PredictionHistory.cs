namespace VetClinicApp.Models;

public class PredictionHistory
{
    public int Id { get; set; }

    public string AnimalType { get; set; }
    public int Age { get; set; }
    public string Gender { get; set; }

    public string PredictedUrgency { get; set; }
    public string Source { get; set; } 

    public DateTime CreatedAt { get; set; }
}
