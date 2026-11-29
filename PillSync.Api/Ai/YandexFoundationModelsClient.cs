//using Microsoft.Extensions.Options;
//using PillSync.Api.Ai.Dto;
//using System.Text.Json;
//using System.Text.Json.Serialization;
//using System.Text.RegularExpressions;

//namespace PillSync.Api.Ai;


//public class YandexFoundationModelsClient : ILlmCompletion
//{
//    private static string? Resolve(string? raw, Dictionary<string, string> canon)
//    {
//        var key = raw?.Trim();
//        if (string.IsNullOrEmpty(key)) return null;
//        if (canon.TryGetValue(key, out var exact)) return exact;

//        // допускаем мелкие искажения: примерно одна ошибка на 6 букв
//        string? best = null;
//        var bestDist = int.MaxValue;
//        var tie = false;
//        foreach (var (k, v) in canon)
//        {
//            var d = Levenshtein(key.ToLowerInvariant(), k.ToLowerInvariant());
//            if (d > Math.Max(1, Math.Min(key.Length, k.Length) / 6)) continue;
//            if (d < bestDist) { best = v; bestDist = d; tie = false; }
//            else if (d == bestDist && v != best) tie = true;
//        }
//        return tie ? null : best;   // два одинаково похожих кандидата → не гадаем
//    }

//    private static int Levenshtein(string a, string b)
//    {
//        var d = new int[a.Length + 1, b.Length + 1];
//        for (var i = 0; i <= a.Length; i++) d[i, 0] = i;
//        for (var j = 0; j <= b.Length; j++) d[0, j] = j;
//        for (var i = 1; i <= a.Length; i++)
//            for (var j = 1; j <= b.Length; j++)
//                d[i, j] = Math.Min(Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1),
//                                   d[i - 1, j - 1] + (a[i - 1] == b[j - 1] ? 0 : 1));
//        return d[a.Length, b.Length];
//    }

//    public Task<string?> CompleteAsync(string system, string user, CancellationToken ct = default)
//    {
//        throw new NotImplementedException();
//    }

//    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
//    {
//        Converters = { new JsonStringEnumConverter() }
//    };

//    private readonly HttpClient _http; // клиент, содержащий apiKey и folderId
//    private readonly YandexAiOptions _opt;
//    private readonly ILogger<YandexFoundationModelsClient> _log;

//    public YandexFoundationModelsClient(
//        HttpClient http, IOptions<YandexAiOptions> opt, ILogger<YandexFoundationModelsClient> log)
//    {
//        _http = http;
//        _opt = opt.Value;
//        _log = log;
//    }





//    private record CheckedPair(string? A, string? B, string? Reason, bool? Interacts);

//    private record ModelOutput(
//        string? Status,
//        List<CheckedPair>? Checked,
//        List<DrugInteraction>? Interactions,
//        List<IntakeScheduleItem>? Schedule);

//}