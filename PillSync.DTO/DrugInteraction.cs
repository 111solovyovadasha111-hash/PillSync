namespace PillSync.DTO;

/// <summary>
/// Информация о взаимодействии двух препаратов.
/// </summary>
/// <param name="DrugA">Название первого препарата.</param>
/// <param name="DrugB">Название второго препарата.</param>
/// <param name="Severity">Степень тяжести взаимодействия.</param>
/// <param name="Description">Описание взаимодействия.</param>
/// <param name="Recommendation">Рекомендация по приему.</param>
/// <param name="Source">Ссылка на источник (необязательно).</param>
public record DrugInteraction(
    string DrugA, string DrugB,
    InteractionSeverity Severity,
    string Description,
    string Recommendation,
    string? Source = null);