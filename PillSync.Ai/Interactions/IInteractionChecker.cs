using PillSync.Ai.Dto;
namespace PillSync.Ai;

/// <summary>
/// Нахождение взаимодействий между препаратами (кэш - SearchApi - парс - кэш)
/// </summary>
public interface IInteractionChecker
{
    Task<InteractionsResponse> CheckInteractionsAsync(
        InteractionCheckRequest request, CancellationToken ct = default);
}