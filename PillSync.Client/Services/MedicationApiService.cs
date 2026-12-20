using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using PillSync.Client.Models;
using PillSync.DTO;
using PillSync.Models;

namespace PillSync.Client.Services
{
    public class MedicationApiService
    {
        private readonly HttpClient _http;
        private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

        public MedicationApiService(HttpClient http)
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

        public async Task<List<MedicationDto>> GetMedicationsAsync()
        {
            try
            {
                EnsureAuthHeader();
                var response = await _http.GetAsync("api/Medications");
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<List<MedicationDto>>(content, JsonOptions) ?? new();
                }
            }
            catch { }
            return new List<MedicationDto>();
        }

        public async Task<List<MedicationDto>> GetAllMedicationsAsync() => await GetMedicationsAsync();

        public async Task<(bool Success, string? ErrorMessage)> CreateMedicationAsync(MedicationCreateDto dto)
        {
            try
            {
                EnsureAuthHeader();
                var response = await _http.PostAsJsonAsync("api/Medications", dto);
                if (response.IsSuccessStatusCode)
                {
                    return (true, null);
                }

                var error = await response.Content.ReadAsStringAsync();
                return (false, error);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<bool> DeleteMedicationAsync(int id)
        {
            try
            {
                EnsureAuthHeader();
                var response = await _http.DeleteAsync($"api/Medications/{id}");
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }
    }
}