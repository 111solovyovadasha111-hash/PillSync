using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Microsoft.JSInterop;

namespace PillSync.Client.Services;

public class AuthApiService
{
    private readonly HttpClient _http;
    private readonly IJSRuntime _js;

    public bool IsAuthenticated { get; private set; }

    public AuthApiService(HttpClient http, IJSRuntime js)
    {
        _http = http;
        _js = js;
    }

    /// <summary>
    /// Проверяет наличие токена в localStorage и восстанавливает сессию при F5.
    /// </summary>
    public async Task<bool> CheckAuthStatusAsync()
    {
        try
        {
            var token = await _js.InvokeAsync<string?>("localStorage.getItem", "authToken");
            if (string.IsNullOrWhiteSpace(token))
            {
                token = TokenStorage.Token;
            }

            IsAuthenticated = !string.IsNullOrWhiteSpace(token);

            if (IsAuthenticated)
            {
                TokenStorage.SaveToken(token!);
                _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
            else
            {
                _http.DefaultRequestHeaders.Authorization = null;
            }
        }
        catch
        {
            IsAuthenticated = false;
        }

        return IsAuthenticated;
    }

    // 1. Отправка кода подтверждения на почту
    public async Task<AuthResult> SendRegistrationCodeAsync(string email)
    {
        try
        {
            var response = await _http.PostAsJsonAsync("api/Auth/send-registration-code", new { email });
            if (response.IsSuccessStatusCode)
            {
                return new AuthResult(true);
            }

            var errorMsg = await response.Content.ReadAsStringAsync();
            return new AuthResult(false, string.IsNullOrWhiteSpace(errorMsg) ? "Не удалось отправить код подтверждения." : errorMsg);
        }
        catch (Exception ex)
        {
            return new AuthResult(false, $"Ошибка соединения: {ex.Message}");
        }
    }

    // 2. Регистрация (email, password, code)
    public async Task<AuthResult> RegisterAsync(string email, string password, string code)
    {
        try
        {
            var payload = new { email, password, code };
            var response = await _http.PostAsJsonAsync("api/Auth/register", payload);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
                if (!string.IsNullOrEmpty(result?.Token))
                {
                    await SaveTokenAsync(result.Token);
                    return new AuthResult(true);
                }

                // Если метод вернул 200 OK без токена, логинимся
                return await LoginAsync(email, password);
            }

            var errorMsg = await response.Content.ReadAsStringAsync();
            return new AuthResult(false, string.IsNullOrWhiteSpace(errorMsg) ? "Неверный код или пароль не соответствует требованиям." : errorMsg);
        }
        catch (Exception ex)
        {
            return new AuthResult(false, $"Ошибка соединения: {ex.Message}");
        }
    }

    // 3. Вход в аккаунт (поддерживает и bool для Login.razor, и AuthResult для Register.razor)
    public async Task<AuthResult> LoginAsync(string email, string password)
    {
        try
        {
            var payload = new { email, password };
            var response = await _http.PostAsJsonAsync("api/Auth/login", payload);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
                if (!string.IsNullOrEmpty(result?.Token))
                {
                    await SaveTokenAsync(result.Token);
                    return new AuthResult(true);
                }
            }

            return new AuthResult(false, "Неверный email или пароль.");
        }
        catch (Exception ex)
        {
            return new AuthResult(false, $"Ошибка соединения: {ex.Message}");
        }
    }

    // 4. Выход из аккаунта
    public async Task LogoutAsync()
    {
        IsAuthenticated = false;
        TokenStorage.ClearToken();
        _http.DefaultRequestHeaders.Authorization = null;
        try
        {
            await _js.InvokeVoidAsync("localStorage.removeItem", "authToken");
        }
        catch
        {
            // Игнорируем ошибки JS interop при размонтировании
        }
    }

    private async Task SaveTokenAsync(string token)
    {
        IsAuthenticated = true;
        TokenStorage.SaveToken(token);
        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        await _js.InvokeVoidAsync("localStorage.setItem", "authToken", token);
    }
}

public class AuthResponseDto
{
    [JsonPropertyName("token")]
    public string? Token { get; set; }
}

// Универсальный результат: неявно приводится к bool и поддерживает деконструкцию (success, error)
public class AuthResult
{
    public bool Success { get; set; }
    public string? Error { get; set; }

    public AuthResult(bool success, string? error = null)
    {
        Success = success;
        Error = error;
    }

    // Позволяет писать: bool ok = await AuthApi.LoginAsync(...)
    public static implicit operator bool(AuthResult result) => result.Success;

    // Позволяет писать: var (success, error) = await AuthApi.RegisterAsync(...)
    public void Deconstruct(out bool success, out string? error)
    {
        success = Success;
        error = Error;
    }
}