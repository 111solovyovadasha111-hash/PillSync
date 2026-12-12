
using PillSync.Ai.Dto;

namespace PillSync.Ai;

public interface IYandexAiClient
{
    Task<InteractionsResponse> CheckInteractionsAsync(
        InteractionCheckRequest request, CancellationToken ct = default);
}