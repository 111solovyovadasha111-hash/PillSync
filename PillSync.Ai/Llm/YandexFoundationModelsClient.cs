using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;


namespace PillSync.Ai;

// Универсальный вызов YandexGPT для вычленения инфы о приеме относительно еды
public class YandexFoundationModelsClient(
    HttpClient http, IOptions<YandexAiOptions> opt, ILogger<YandexFoundationModelsClient> log)
    : ILlmCompletion
{
    private readonly YandexAiOptions _opt = opt.Value;

    public async Task<string?> CompleteAsync(string system, string user, CancellationToken ct = default)
    {
        var payload = new
        {
            modelUri = ModelUri(),
            completionOptions = new Dictionary<string, object>
            {
                ["stream"] = false,
                ["temperature"] = _opt.Temperature,
                ["maxTokens"] = _opt.MaxTokens.ToString() 
            },
            messages = new[]
            {
                new { role = "system", text = system },
                new { role = "user", text = user }
            }
        };

        HttpResponseMessage response;
        try
        {
            response = await http.PostAsJsonAsync("foundationModels/v1/completion", payload, ct);
        }
        catch (Exception ex) when (!ct.IsCancellationRequested)
        {
            throw new AiUnavailableException("Сервис ИИ недоступен", ex);
        }

        using (response)
        {
            if (!response.IsSuccessStatusCode)
            {
                log.LogWarning("YandexGPT вернул {Status}", (int)response.StatusCode);
                throw new AiUnavailableException($"Сервис ИИ вернул {(int)response.StatusCode}");
            }

            var raw = await response.Content.ReadAsStringAsync(ct);
            return ExtractText(raw);
        }
    }

    private string ModelUri() =>
        string.IsNullOrWhiteSpace(_opt.ModelVersion)
            ? $"gpt://{_opt.FolderId}/{_opt.Model}"
            : $"gpt://{_opt.FolderId}/{_opt.Model}/{_opt.ModelVersion}";

    // Достаёт текст первой альтернативы. Обрезанный ответ (не FINAL) считаем неполным.
    private string? ExtractText(string raw)
    {
        try
        {
            using var doc = JsonDocument.Parse(raw);
            var alt = doc.RootElement.GetProperty("result").GetProperty("alternatives")[0];

            var status = alt.TryGetProperty("status", out var st) ? st.GetString() : null;
            if (status is not null && status != "ALTERNATIVE_STATUS_FINAL")
            {
                log.LogWarning("YandexGPT: статус ответа {Status}", status);
                return null;
            }

            return alt.GetProperty("message").GetProperty("text").GetString();
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException
                                       or InvalidOperationException or IndexOutOfRangeException)
        {
            log.LogWarning("YandexGPT: неожиданный формат ответа");
            return null;
        }
    }
}