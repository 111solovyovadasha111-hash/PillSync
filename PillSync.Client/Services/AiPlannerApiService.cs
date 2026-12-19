using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.JSInterop;

namespace PillSync.Client.Services;

public class AiPlannerApiService
{
    private readonly HttpClient _http;
    private readonly IJSRuntime _js;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public AiPlannerApiService(HttpClient http, IJSRuntime js)
    {
        _http = http;
        _js = js;
    }

    private async Task EnsureAuthHeaderAsync()
    {
        try
        {
            var token = await _js.InvokeAsync<string?>("localStorage.getItem", "authToken");
            if (!string.IsNullOrEmpty(token))
            {
                _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
        }
        catch { }
    }

    // 1. ИИ-проверка взаимодействий в курсе (/api/ai/interactions)
    public async Task<InteractionsResponseDto?> CheckInteractionsAsync(List<int> medicationIds)
    {
        try
        {
            await EnsureAuthHeaderAsync();
            var response = await _http.PostAsJsonAsync("api/ai/interactions", new { medicationIds });
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<InteractionsResponseDto>(content, JsonOptions);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[AiApi] Ошибка CheckInteractions: {ex.Message}");
        }
        return null;
    }

    // 2. ИИ-рекомендации по времени и приёму пищи (/api/ai/medications-intake)
    public async Task<MedicationsIntakeResponseDto?> GetMedicationsIntakeAsync(List<int> medicationIds)
    {
        try
        {
            await EnsureAuthHeaderAsync();
            var response = await _http.PostAsJsonAsync("api/ai/medications-intake", new { medicationIds });
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<MedicationsIntakeResponseDto>(content, JsonOptions);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[AiApi] Ошибка GetMedicationsIntake: {ex.Message}");
        }
        return null;
    }

    // 3. ИИ-проверка курса с продуктом / алкоголем (/api/ai/product-check)
    public async Task<ProductCheckResponseDto?> CheckProductCompatibilityAsync(List<int> medicationIds, string product)
    {
        try
        {
            await EnsureAuthHeaderAsync();
            var response = await _http.PostAsJsonAsync("api/ai/product-check", new { medicationIds, product });
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<ProductCheckResponseDto>(content, JsonOptions);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[AiApi] Ошибка CheckProductCompatibility: {ex.Message}");
        }
        return null;
    }

    // 4. Проверка пары препаратов (сценарий добавления к курсу: /api/ai/test/pair)
    public async Task<string?> CheckPairAsync(string drugAName, string drugBName)
    {
        try
        {
            await EnsureAuthHeaderAsync();
            var payload = new
            {
                a = new { name = drugAName, activeIngredient = drugAName, dose = "", doseUnit = "", releaseForm = "Unknown" },
                b = new { name = drugBName, activeIngredient = drugBName, dose = "", doseUnit = "", releaseForm = "Unknown" }
            };

            var response = await _http.PostAsJsonAsync("api/ai/test/pair", payload);
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsStringAsync();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[AiApi] Ошибка CheckPair: {ex.Message}");
        }
        return null;
    }
}

// DTO для /api/ai/interactions
public class InteractionsResponseDto
{
    public string Status { get; set; } = "";
    public List<InteractionItemDto> Interactions { get; set; } = new();
    public string? Message { get; set; }
    public string? Disclaimer { get; set; }
}

public class InteractionItemDto
{
    public string DrugA { get; set; } = "";
    public string DrugB { get; set; } = "";
    public string Severity { get; set; } = "None";
    public string Description { get; set; } = "";
    public string Recommendation { get; set; } = "";
    public string? Source { get; set; }
}

// DTO для /api/ai/medications-intake
public class MedicationsIntakeResponseDto
{
    public List<MedicationIntakeItemDto> Medications { get; set; } = new();
}

public class MedicationIntakeItemDto
{
    public int MedicationId { get; set; }
    public string Name { get; set; } = "";
    public string MealRelation { get; set; } = "Unknown";
    public int OffsetMinutes { get; set; }
    public string? Recommendation { get; set; }
}

// DTO для /api/ai/product-check
public class ProductCheckResponseDto
{
    public string Verdict { get; set; } = "Unknown";
    public string Product { get; set; } = "";
    public List<ProductFindingItemDto> Findings { get; set; } = new();
    public string? Message { get; set; }
}

public class ProductFindingItemDto
{
    public string Medication { get; set; } = "";
    public string Verdict { get; set; } = "Unknown";
    public string Evidence { get; set; } = "";
    public string? SourceUrl { get; set; }
}