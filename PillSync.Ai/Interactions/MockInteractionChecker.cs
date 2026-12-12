using PillSync.Ai.Dto;
using PillSync.DTO;

namespace PillSync.Ai;

/// <summary>
/// Заглушка, если при нахождении взаимодействий поставлен UseGroundedInteractions=false в YandexAiOptions
/// </summary>
public class MockInteractionChecker : IInteractionChecker
{
    public Task<InteractionsResponse> CheckInteractionsAsync(
        InteractionCheckRequest request, CancellationToken ct = default)
    {
        var names = request.Medications.Select(m => m.Name.Trim().ToLowerInvariant()).ToList();
        var interactions = new List<DrugInteraction>();

        // кофликт лекарств для мока
        if (names.Contains("аспирин") && names.Contains("варфарин"))
            interactions.Add(new DrugInteraction("Аспирин", "Варфарин",
                InteractionSeverity.Major,
                "Повышенный риск кровотечений (тестовые данные).",
                "Не принимать вместе без назначения врача."));

      
        return Task.FromResult(new InteractionsResponse(CheckStatus.Completed, interactions, "зашлушка с конфликтом лекартсв"));
    }
}