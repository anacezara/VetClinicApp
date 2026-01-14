using Grpc.Core;
using Microsoft.ML;
using VetClinicGrpcService;
namespace VetClinicGrpcService.Services;


public class TriageGrpcService : TriageService.TriageServiceBase
{
    private readonly PredictionEngine<UrgencyModel.ModelInput, UrgencyModel.ModelOutput> _predictionEngine;

    public TriageGrpcService()
    {
        var mlContext = new MLContext();

        string modelPath = "UrgencyModel.mlnet";
        var mlModel = mlContext.Model.Load(modelPath, out _);

        _predictionEngine = mlContext.Model
            .CreatePredictionEngine<UrgencyModel.ModelInput, UrgencyModel.ModelOutput>(mlModel);
    }

    public override Task<UrgencyReply> PredictUrgency(
        UrgencyRequest request, ServerCallContext context)
    {
        var input = new UrgencyModel.ModelInput
        {
            Animal_Type = request.AnimalType,
            Age = request.Age,
            Gender = request.Gender,
            Weight = request.Weight,

            Appetite_Loss = request.AppetiteLoss,
            Vomiting = request.Vomiting,
            Diarrhea = request.Diarrhea,
            Coughing = request.Coughing,
            Labored_Breathing = request.LaboredBreathing,
            Lameness = request.Lameness,
            Skin_Lesions = request.SkinLesions,
            Nasal_Discharge = request.NasalDischarge,
            Eye_Discharge = request.EyeDischarge,

            Body_Temperature = request.BodyTemperature,
            Heart_Rate = request.HeartRate
        };

        var prediction = _predictionEngine.Predict(input);

        var reply = new UrgencyReply
        {
            PredictedLabel = prediction.PredictedLabel,
            Message = prediction.PredictedLabel switch
            {
                "High Risk" => "Intervenție imediată recomandată",
                "Medium Risk" => "Consultație necesară în scurt timp",
                _ => "Monitorizare și control de rutină"
            }
        };

        return Task.FromResult(reply);
    }
}
