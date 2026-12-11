using PillSync.Api.Ai.Dto;

namespace PillSync.Api.Ai;

public interface IYandexAiClient
{
    Task<InteractionsResponse> CheckInteractionsAsync(
        InteractionCheckRequest request, CancellationToken ct = default);
}