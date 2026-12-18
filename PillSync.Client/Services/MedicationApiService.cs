using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace PillSync.Client.Services;

public class MedicationApiService
{
    private readonly HttpClient _http;

    public MedicationApiService(HttpClient http)
    {
        _http = http;
    }

    private void SetAuthHeader()
    {
        if (TokenStorage.IsLoggedIn)
        {
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", TokenStorage.Token);
        }
    }

    public async Task<List<MedicationDto>> GetMedicationsAsync()
    {
        SetAuthHeader();
        try
        {
            var response = await _http.GetFromJsonAsync<List<MedicationDto>>("api/Medications");
            return response ?? new List<MedicationDto>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при получении лекарств: {ex.Message}");
            return new List<MedicationDto>();
        }
    }

    public async Task<bool> CreateMedicationAsync(CreateMedicationDto dto)
    {
        SetAuthHeader();
        try
        {
            var response = await _http.PostAsJsonAsync("api/Medications", dto);
            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Ошибка создания препарата ({response.StatusCode}): {errorBody}");
            }
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при создании препарата: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> UpdateMedicationTimeAsync(MedicationDto med, List<string> newIntakeTimes)
    {
        SetAuthHeader();
        try
        {
            var payload = new
            {
                name = med.Name,
                activeIngredient = med.ActiveIngredient ?? med.Name,
                dose = med.Dose,
                doseUnit = med.DoseUnit,
                startDate = med.StartDate,
                endDate = med.EndDate,
                intakeTimes = newIntakeTimes,
                releaseForm = string.IsNullOrEmpty(med.ReleaseForm) ? "Tablet" : med.ReleaseForm,
                frequency = string.IsNullOrEmpty(med.Frequency) ? "Daily" : med.Frequency,
                interval = med.Interval > 0 ? med.Interval : 1,
                dosesPerDay = newIntakeTimes.Count > 0 ? newIntakeTimes.Count : 1
            };

            var response = await _http.PutAsJsonAsync($"api/Medications/{med.Id}", payload);
            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Ошибка обновления времени ({response.StatusCode}): {errorBody}");
            }
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[API Error UpdateMedicationTime]: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> DeleteMedicationAsync(int medicationId)
    {
        SetAuthHeader();
        try
        {
            var response = await _http.DeleteAsync($"api/Medications/{medicationId}");
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при удалении препарата: {ex.Message}");
            return false;
        }
    }
}

public class MedicationDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? ActiveIngredient { get; set; }
    public string? Dose { get; set; }
    public string? DoseUnit { get; set; }
    public DateTime StartDate { get; set; } = DateTime.Today;
    public DateTime EndDate { get; set; } = DateTime.Today;
    public List<string> IntakeTimes { get; set; } = new();
    public string? ReleaseForm { get; set; }
    public string? Frequency { get; set; }
    public int Interval { get; set; }
    public int DosesPerDay { get; set; }
}

public class CreateMedicationDto
{
    public string Name { get; set; } = "";
    public string? ActiveIngredient { get; set; }
    public string? Dose { get; set; }
    public string? DoseUnit { get; set; }
    public DateTime StartDate { get; set; } = DateTime.UtcNow;
    public DateTime EndDate { get; set; } = DateTime.UtcNow.AddDays(30);
    public List<string> IntakeTimes { get; set; } = new();
    public string ReleaseForm { get; set; } = "Tablet";
    public string Frequency { get; set; } = "Daily";
    public int Interval { get; set; } = 1;
    public int DosesPerDay { get; set; } = 1;
}