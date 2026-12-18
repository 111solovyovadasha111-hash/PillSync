using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace PillSync.Client.Services
{
    public class AiPlannerApiService
    {
        private readonly HttpClient _http;

        public AiPlannerApiService(HttpClient http)
        {
            _http = http;
        }

        private void EnsureAuthHeader()
        {
            if (!string.IsNullOrEmpty(TokenStorage.Token))
            {
                _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TokenStorage.Token);
            }
        }

        // Шаг 1: Проверяем совместимость выбранных препаратов через ИИ
        public async Task<List<DrugInteractionResult>> CheckInteractionsAsync(List<int> medicationIds)
        {
            EnsureAuthHeader();
            var response = await _http.PostAsJsonAsync("api/ai/interactions", new { medicationIds });
            
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<DrugInteractionResult>>() ?? new();
            }

            return new();
        }

        // Шаг 2: Передаем препараты и найденные конфликты в IntakePlanner Даши
        public async Task<SchedulePlanResponse?> BuildPlanAsync(object schedulePlanRequest)
        {
            EnsureAuthHeader();
            var response = await _http.PostAsJsonAsync("api/ai/schedule-plan", schedulePlanRequest);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<SchedulePlanResponse>();
            }

            return null;
        }
    }

    public class DrugInteractionResult
    {
        public string Drug1 { get; set; } = "";
        public string Drug2 { get; set; } = "";
        public string Description { get; set; } = "";
        public string Severity { get; set; } = ""; // Например: Warning / Danger
    }

    public class SchedulePlanResponse
    {
        public List<DosePlanItem> Doses { get; set; } = new();
    }

    public class DosePlanItem
    {
        public int MedicationId { get; set; }
        public string MedicationName { get; set; } = "";
        public string RecommendedTime { get; set; } = "";
        public string Instruction { get; set; } = "";
    }
}