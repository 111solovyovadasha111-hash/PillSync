namespace PillSync.Api.Ai;

public interface ILlmCompletion
{
    Task<string?> CompleteAsync(string system, string user, CancellationToken ct = default);
}