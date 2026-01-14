using Grpc.Net.Client;
using Microsoft.AspNetCore.Mvc;
using VetClinicGrpcService;
using VetClinicApp.Models;  

namespace VetClinicApp.Controllers
{
    public class TriageGrpcController : Controller
    {
        private readonly GrpcChannel _channel;

        public TriageGrpcController()
        {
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

            return View(model);
        }
    }
}
