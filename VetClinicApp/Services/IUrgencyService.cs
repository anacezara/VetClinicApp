using VetClinicApp.Models;

namespace VetClinicApp.Services
{
    public interface IUrgencyService
    {
        Task<string> PredictUrgencyAsync(AnimalInput input);
    }
}
