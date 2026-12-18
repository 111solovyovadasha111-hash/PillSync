using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.JSInterop;

namespace PillSync.Client.Services;

public class ProfileApiService
{
    private readonly HttpClient _http;
    private readonly IJSRuntime _js;

    public ProfileApiService(HttpClient http, IJSRuntime js)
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
        catch { }
    }

    public async Task<UserProfileDto?> GetProfileAsync()
    {
        try
        {
            await SetAuthHeaderAsync();
            return await _http.GetFromJsonAsync<UserProfileDto>("api/Profile");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ProfileApi] Ошибка загрузки профиля: {ex.Message}");
            return null;
        }
    }

    public async Task<bool> UpdateProfileAsync(UserProfileDto profile)
    {
        try
        {
            await SetAuthHeaderAsync();
            var response = await _http.PutAsJsonAsync("api/Profile", profile);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ProfileApi] Ошибка сохранения профиля: {ex.Message}");
            return false;
        }
    }
}

public class UserProfileDto
{
    public string? FullName { get; set; }
    public string? Email { get; set; }
    public int? Age { get; set; }
    public string? Gender { get; set; }
    public double? Weight { get; set; }
    public List<string> ChronicDiseases { get; set; } = new(); // Бэкенд ждет именно List<string>
    public bool RemindersEnabled { get; set; } = true;
}