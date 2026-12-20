using System.Net.Http.Headers;
using System.Text.Json;
using PillSync.DTO;

namespace PillSync.Client.Services
{
    public class EventsApiService
    {
        private readonly HttpClient _http;
        private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

        public EventsApiService(HttpClient http)
        {
            _http = http;
        }

        private void EnsureAuthHeader()
        {
            if (TokenStorage.IsLoggedIn)
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", TokenStorage.Token);
            }
        }

        public async Task<List<DoseEventDto>> GetEventsAsync(DateTime? date = null)
        {
            try
            {
                EnsureAuthHeader();
                var url = date.HasValue 
                    ? $"api/Events?date={date.Value:yyyy-MM-dd}" 
                    : "api/Events";

                var response = await _http.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<List<DoseEventDto>>(content, JsonOptions) ?? new();
                }
            }
            catch { }
            return new List<DoseEventDto>();
        }

        public async Task<bool> MarkEventAsync(int eventId, string status = "Taken")
        {
            try
            {
                EnsureAuthHeader();
                var response = await _http.PatchAsync($"api/Events/{eventId}/mark?status={status}", null);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }
    }
}