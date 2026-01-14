using VetClinicApp.Models;
using System.Text.Json;

namespace VetClinicApp.Services
{
    public class UrgencyService : IUrgencyService
    {
        private readonly HttpClient _httpClient;

        public UrgencyService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> PredictUrgencyAsync(AnimalInput input)
        {
            var response = await _httpClient.PostAsJsonAsync("/predict", input);

            response.EnsureSuccessStatusCode();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var result = await response.Content.ReadFromJsonAsync<MLApiResponse>(options);

            return result?.PredictedLabel;
        }

        private class MLApiResponse
        {
            public string PredictedLabel { get; set; }
        }
    }
}
