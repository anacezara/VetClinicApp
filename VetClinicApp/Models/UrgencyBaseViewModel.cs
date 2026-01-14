namespace VetClinicApp.Models
{
    public class UrgencyBaseViewModel
    {
        public string Animal_Type { get; set; }
        public float Age { get; set; }
        public string Gender { get; set; }
        public float Weight { get; set; }

        public bool Appetite_Loss { get; set; }
        public bool Vomiting { get; set; }
        public bool Diarrhea { get; set; }
        public bool Coughing { get; set; }
        public bool Labored_Breathing { get; set; }
        public bool Lameness { get; set; }
        public bool Skin_Lesions { get; set; }
        public bool Nasal_Discharge { get; set; }
        public bool Eye_Discharge { get; set; }

        public float Body_Temperature { get; set; }
        public float Heart_Rate { get; set; }
    }

}
