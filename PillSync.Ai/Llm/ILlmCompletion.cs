namespace PillSync.Ai;

/// <summary>
/// универсальный метод обращения к ии для парса ответа SearchApi (для правил приема и взаимодействия с едой)
/// </summary>
public interface ILlmCompletion
{
    Task<string?> CompleteAsync(string system, string user, CancellationToken ct = default);
}