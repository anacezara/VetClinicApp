using Grpc.Net.Client;
using Microsoft.AspNetCore.Mvc;
using VetClinicApp.Data;
using VetClinicApp.Models;  
using VetClinicGrpcService;

namespace VetClinicApp.Controllers
{
    public class TriageGrpcController : Controller
    {
        private readonly GrpcChannel _channel;
        private readonly VetClinicContext _context;

        public TriageGrpcController(VetClinicContext context)
        {
            _context = context;
            _channel = GrpcChannel.ForAddress("https://localhost:7209");
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new UrgencyGrpcViewModel());
        }

        [HttpPost]
        public IActionResult Index(UrgencyGrpcViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var client = new TriageService.TriageServiceClient(_channel);

            var request = new UrgencyRequest
            {
                AnimalType = model.Animal_Type,
                Age = model.Age,
                Gender = model.Gender,
                Weight = model.Weight,

                AppetiteLoss = model.Appetite_Loss,
                Vomiting = model.Vomiting,
                Diarrhea = model.Diarrhea,
                Coughing = model.Coughing,
                LaboredBreathing = model.Labored_Breathing,
                Lameness = model.Lameness,
                SkinLesions = model.Skin_Lesions,
                NasalDischarge = model.Nasal_Discharge,
                EyeDischarge = model.Eye_Discharge,

                BodyTemperature = model.Body_Temperature,
                HeartRate = model.Heart_Rate
            };

            var reply = client.PredictUrgency(request);

            model.PredictedUrgency = reply.PredictedLabel;
            model.Message = reply.Message;

            _context.PredictionHistories.Add(new PredictionHistory
            {
                AnimalType = model.Animal_Type,
                Age = (int)model.Age,
                Gender = model.Gender,
                PredictedUrgency = model.PredictedUrgency,
                Source = "gRPC",
                CreatedAt = DateTime.Now
            });

            _context.SaveChanges();

            return View(model);

        }
    }
}
