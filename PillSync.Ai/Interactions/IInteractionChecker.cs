
namespace PillSync.Ai;

/// <summary>
/// Нахождение взаимодействий между препаратами
/// </summary>
public interface IInteractionChecker
{
    Task<InteractionsResponse> CheckInteractionsAsync(
        InteractionCheckRequest request, CancellationToken ct = default);
}