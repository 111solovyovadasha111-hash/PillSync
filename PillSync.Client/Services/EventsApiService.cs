using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.JSInterop;

namespace PillSync.Client.Services;

public class EventsApiService
{
    private readonly HttpClient _http;
    private readonly IJSRuntime _js;

    public EventsApiService(HttpClient http, IJSRuntime js)
    {
        _http = http;
        _js = js;
    }

    private async Task SetAuthHeaderAsync()
    {
        try
        {
            var token = await _js.InvokeAsync<string?>("localStorage.getItem", "authToken");
            if (!string.IsNullOrEmpty(token))
            {
                _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
        }
        catch
        {
        }
    }

    public async Task<List<DoseEventDto>> GetEventsAsync(DateTime date)
    {
        try
        {
            await SetAuthHeaderAsync();

            // Передаем дату ровно в полночь UTC без сдвига дня из-за локального часового пояса
            var utcDate = DateTime.SpecifyKind(date.Date, DateTimeKind.Utc);
            var isoDate = utcDate.ToString("yyyy-MM-ddTHH:mm:ssZ");

            Console.WriteLine($"[EventsApi] Запрос событий на дату: {isoDate}");
            var events = await _http.GetFromJsonAsync<List<DoseEventDto>>($"api/Events?date={isoDate}");
            Console.WriteLine($"[EventsApi] Получено событий из БД: {events?.Count ?? 0}");
            return events ?? new();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[EventsApi] Ошибка GetEventsAsync: {ex.Message}");
            return new();
        }
    }

    public async Task<bool> MarkEventAsync(int eventId, string status)
    {
        try
        {
            await SetAuthHeaderAsync();
            Console.WriteLine($"[EventsApi] Отправка PATCH api/Events/{eventId}/mark?status={status}");
            var response = await _http.PatchAsync($"api/Events/{eventId}/mark?status={status}", null);
            Console.WriteLine($"[EventsApi] Статус ответа сервера: {response.StatusCode}");
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[EventsApi] Ошибка MarkEventAsync: {ex.Message}");
            return false;
        }
    }
}

public class DoseEventDto
{
    public int Id { get; set; }
    public DateTime ScheduledAt { get; set; }
    public string Status { get; set; } = "Pending";

    public string? MedicationName { get; set; }
    public string? Dose { get; set; }
    public string? DoseUnit { get; set; }

    public MedicationDto? Medication { get; set; }

    public string DisplayName => !string.IsNullOrEmpty(MedicationName)
        ? MedicationName
        : (Medication?.Name ?? "Препарат");

    public string DisplayDose => !string.IsNullOrEmpty(Dose)
        ? (string.IsNullOrEmpty(DoseUnit) ? Dose : $"{Dose} {DoseUnit}".Trim())
        : (!string.IsNullOrEmpty(Medication?.Dose) ? $"{Medication.Dose} {Medication.DoseUnit}".Trim() : "");
}