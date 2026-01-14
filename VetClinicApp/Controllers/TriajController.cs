using Microsoft.AspNetCore.Mvc;
using VetClinicApp.Data;
using VetClinicApp.Models;
using VetClinicApp.Services;

namespace VetClinicApp.Controllers
{
    public class TriajController : Controller
    {
        private readonly IUrgencyService _urgencyService;
        private readonly VetClinicContext _context;


        public TriajController(IUrgencyService urgencyService, VetClinicContext context)
        {
            _context = context;
            _urgencyService = urgencyService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var model = new UrgencyViewModel();
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Index(UrgencyViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var apiInput = new AnimalInput
            {
                Animal_Type = model.Animal_Type,
                Age = model.Age,
                Gender = model.Gender,
                Weight = model.Weight,

                Appetite_Loss = model.Appetite_Loss,
                Vomiting = model.Vomiting,
                Diarrhea = model.Diarrhea,
                Coughing = model.Coughing,
                Labored_Breathing = model.Labored_Breathing,
                Lameness = model.Lameness,
                Skin_Lesions = model.Skin_Lesions,
                Nasal_Discharge = model.Nasal_Discharge,
                Eye_Discharge = model.Eye_Discharge,

                Body_Temperature = model.Body_Temperature,
                Heart_Rate = model.Heart_Rate
            };

            var prediction = await _urgencyService.PredictUrgencyAsync(apiInput);

            model.Urgency = prediction;

            _context.PredictionHistories.Add(new PredictionHistory
            {
                AnimalType = model.Animal_Type,
                Age = (int)model.Age,
                Gender = model.Gender,
                PredictedUrgency = model.Urgency,
                Source = "REST",
                CreatedAt = DateTime.Now
            });

            await _context.SaveChangesAsync();

            return View(model);
        }
    }
}
