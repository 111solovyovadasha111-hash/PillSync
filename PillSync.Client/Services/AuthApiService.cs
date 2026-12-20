using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.JSInterop;
using PillSync.DTO;

namespace PillSync.Client.Services
{
    public class AuthApiService
    {
        private readonly HttpClient _http;
        private readonly IJSRuntime _js;
        private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

        public bool IsAuthenticated => TokenStorage.IsLoggedIn;

        public AuthApiService(HttpClient http, IJSRuntime js)
        {
            _http = http;
            _js = js;
        }

        public async Task<bool> CheckAuthStatusAsync()
        {
            if (string.IsNullOrEmpty(TokenStorage.Token))
            {
                try
                {
                    var token = await _js.InvokeAsync<string?>("localStorage.getItem", "authToken");
                    if (!string.IsNullOrEmpty(token))
                    {
                        TokenStorage.SaveToken(token);
                    }
                }
                catch { }
            }
            return IsAuthenticated;
        }

        public async Task<(bool Success, string? ErrorMessage)> SendRegistrationCodeAsync(string email)
        {
            try
            {
                var dto = new SendRegistrationCodeDto { Email = email.Trim() };
                var response = await _http.PostAsJsonAsync("api/Auth/send-registration-code", dto);
                if (response.IsSuccessStatusCode) return (true, null);

                var error = await response.Content.ReadAsStringAsync();
                return (false, error);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<(bool Success, string? ErrorMessage)> RegisterAsync(string email, string password, string code)
        {
            try
            {
                var dto = new RegisterDto
                {
                    Email = email.Trim(),
                    Password = password,
                    Code = code.Trim()
                };

                var response = await _http.PostAsJsonAsync("api/Auth/register", dto);
                if (response.IsSuccessStatusCode) return (true, null);

                var error = await response.Content.ReadAsStringAsync();
                return (false, error);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<bool> LoginAsync(string email, string password)
        {
            try
            {
                var dto = new LoginDto
                {
                    Email = email.Trim(),
                    Password = password
                };

                var response = await _http.PostAsJsonAsync("api/Auth/login", dto);
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<JsonElement>(JsonOptions);
                    if (result.TryGetProperty("token", out var tokenProp))
                    {
                        var token = tokenProp.GetString();
                        if (!string.IsNullOrEmpty(token))
                        {
                            TokenStorage.SaveToken(token);
                            try
                            {
                                await _js.InvokeVoidAsync("localStorage.setItem", "authToken", token);
                            }
                            catch { }
                            return true;
                        }
                    }
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        public async Task LogoutAsync()
        {
            TokenStorage.ClearToken();
            try
            {
                await _js.InvokeVoidAsync("localStorage.removeItem", "authToken");
            }
            catch { }
        }
    }
}