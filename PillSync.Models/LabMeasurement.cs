namespace PillSync.Models;

/// <summary>
/// Конкретный показатель в рамках лабораторного анализа.
/// </summary>
public class LabMeasurement
{
    /// <summary>Уникальный идентификатор показателя.</summary>
    public int Id { get; set; }

    /// <summary>Идентификатор связанного анализа.</summary>
    public int AnalysisId { get; set; }

    /// <summary>Название показателя.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Числовое значение показателя.</summary>
    public double Value { get; set; }

    /// <summary>Единица измерения.</summary>
    public string Unit { get; set; } = string.Empty;

    /// <summary>Минимальное референсное значение.</summary>
    public double ReferenceMin { get; set; }

    /// <summary>Максимальное референсное значение.</summary>
    public double ReferenceMax { get; set; }
}