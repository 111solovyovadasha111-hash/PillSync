using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace PillSync.Client.Services
{
    public class AuthApiService
    {
        private readonly HttpClient _http;

        public AuthApiService(HttpClient http)
        {
            _http = http;
        }

        public async Task<bool> LoginAsync(string email, string password)
        {
            try
            {
                var dto = new { email, password };
                var response = await _http.PostAsJsonAsync("api/Auth/login", dto);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<LoginResponseDto>();
                    var token = result?.ActualToken;

                    if (!string.IsNullOrEmpty(token))
                    {
                        TokenStorage.SaveToken(token);
                        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при логине: {ex.Message}");
            }

            return false;
        }
    }

    public class LoginResponseDto
    {
        [JsonPropertyName("token")]
        public string? Token { get; set; }

        [JsonPropertyName("accessToken")]
        public string? AccessToken { get; set; }

        public string ActualToken => Token ?? AccessToken ?? "";
    }
}