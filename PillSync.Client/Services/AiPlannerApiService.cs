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

    // 2. Генерация оптимизированного расписания (/api/Planner/schedule-plan)
    public async Task<SchedulePlanResponseDto?> GetSchedulePlanAsync(List<MedicationInputDto> medications, List<InteractionItemDto> interactions)
    {
        try
        {
            await EnsureAuthHeaderAsync();
            var payload = new SchedulePlanRequestDto
            {
                Medications = medications,
                Interactions = interactions
            };

            var response = await _http.PostAsJsonAsync("api/Planner/schedule-plan", payload);
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<SchedulePlanResponseDto>(content, JsonOptions);
            }

            var err = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"[AiApi] Ошибка POST api/Planner/schedule-plan: {response.StatusCode} - {err}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[AiApi] Ошибка GetSchedulePlan: {ex.Message}");
        }
        return null;
    }

    // 3. ИИ-рекомендации по времени и приёму пищи (/api/ai/medications-intake)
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

    // 4. ИИ-проверка курса с продуктом / алкоголем (/api/ai/product-check)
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

    // 5. Проверка пары препаратов (сценарий добавления к курсу: /api/ai/test/pair)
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

// ===== DTO ДЛЯ INTAKE PLANNER (/api/Planner/schedule-plan) =====

public class SchedulePlanRequestDto
{
    [JsonPropertyName("medications")]
    public List<MedicationInputDto> Medications { get; set; } = new();

    [JsonPropertyName("interactions")]
    public List<InteractionItemDto> Interactions { get; set; } = new();
}

public class SchedulePlanResponseDto
{
    [JsonPropertyName("doses")]
    public List<PlanDoseDto> Doses { get; set; } = new();

    [JsonPropertyName("asNeeded")]
    public List<string> AsNeeded { get; set; } = new();

    [JsonPropertyName("allConstraintsMet")]
    public bool AllConstraintsMet { get; set; }
}

public class PlanDoseDto
{
    [JsonPropertyName("medication")]
    public string Medication { get; set; } = "";

    [JsonPropertyName("time")]
    public string Time { get; set; } = "";

    [JsonPropertyName("instruction")]
    public string Instruction { get; set; } = "";
}

public class MedicationInputDto
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = "";

    [JsonPropertyName("activeIngredient")]
    public string ActiveIngredient { get; set; } = "";

    [JsonPropertyName("dose")]
    public string Dose { get; set; } = "";

    [JsonPropertyName("doseUnit")]
    public string DoseUnit { get; set; } = "";

    [JsonPropertyName("intake")]
    public IntakeSettingsDto? Intake { get; set; }

    [JsonPropertyName("releaseForm")]
    public string ReleaseForm { get; set; } = "Unknown";
}

public class IntakeSettingsDto
{
    [JsonPropertyName("frequency")]
    public string Frequency { get; set; } = "Daily";

    [JsonPropertyName("interval")]
    public int Interval { get; set; } = 1;

    [JsonPropertyName("dosesPerDay")]
    public int DosesPerDay { get; set; } = 1;

    [JsonPropertyName("meal")]
    public string Meal { get; set; } = "Unknown";

    [JsonPropertyName("offsetMinutes")]
    public int OffsetMinutes { get; set; } = 0;
}

// ===== DTO ДЛЯ /api/ai/interactions =====

public class InteractionsResponseDto
{
    public string Status { get; set; } = "";
    public List<InteractionItemDto> Interactions { get; set; } = new();
    public string? Message { get; set; }
    public string? Disclaimer { get; set; }
}

public class InteractionItemDto
{
    [JsonPropertyName("drugA")]
    public string DrugA { get; set; } = "";

    [JsonPropertyName("drugB")]
    public string DrugB { get; set; } = "";

    [JsonPropertyName("severity")]
    public string Severity { get; set; } = "None";

    [JsonPropertyName("description")]
    public string Description { get; set; } = "";

    [JsonPropertyName("recommendation")]
    public string Recommendation { get; set; } = "";

    [JsonPropertyName("source")]
    public string? Source { get; set; }
}

// ===== DTO ДЛЯ /api/ai/medications-intake =====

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
    public string? SourceUrl { get; set; }
    public string? Evidence { get; set; }
}

// ===== DTO ДЛЯ /api/ai/product-check =====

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