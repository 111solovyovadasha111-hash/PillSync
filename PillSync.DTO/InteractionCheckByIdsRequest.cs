namespace PillSync.DTO;

/// <summary>
/// Запрос на проверку взаимодействий по списку ID препаратов.
/// </summary>
/// <param name="MedicationIds">Список ID препаратов для проверки.</param>
public record InteractionCheckByIdsRequest(IReadOnlyList<int> MedicationIds);