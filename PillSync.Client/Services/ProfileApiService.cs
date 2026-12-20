using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using PillSync.DTO;

namespace PillSync.Client.Services
{
    public class ProfileApiService
    {
        private readonly HttpClient _http;
        private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

        public ProfileApiService(HttpClient http)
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

        public async Task<UserProfileDto?> GetProfileAsync()
        {
            try
            {
                EnsureAuthHeader();
                var response = await _http.GetAsync("api/Profile");
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<UserProfileDto>(content, JsonOptions);
                }
            }
            catch { }
            return null;
        }

        public async Task<bool> UpdateProfileAsync(UserProfileDto profile)
        {
            try
            {
                EnsureAuthHeader();
                var response = await _http.HttpPutAsJsonAsync("api/Profile", profile);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }
    }

    // Метод расширения для совместимости со старыми вызовами PutAsJsonAsync
    internal static class HttpClientJsonExtensions
    {
        public static async Task<HttpResponseMessage> HttpPutAsJsonAsync<T>(this HttpClient client, string requestUri, T value)
        {
            return await client.PutAsJsonAsync(requestUri, value);
        }
    }
}