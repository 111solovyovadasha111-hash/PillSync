using System.ComponentModel.DataAnnotations;
using PillSync.Models;

namespace PillSync.DTO.DTOs;

public class MedicationCreateDto
{
    [Required(ErrorMessage = "Название препарата обязательно")]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(200)]
    public string ActiveIngredient { get; set; } = string.Empty;

    [Required(ErrorMessage = "Дозировка обязательна")]
    [MaxLength(50)]
    public string Dose { get; set; } = string.Empty;

    [Required(ErrorMessage = "Единица измерения обязательна")]
    [MaxLength(20)]
    public string DoseUnit { get; set; } = string.Empty;

    [Required(ErrorMessage = "Дата начала приема обязательна")]
    public DateTime StartDate { get; set; }

    public DateTime? EndDate { get; set; }
    public List<TimeOnly> IntakeTimes { get; set; } = new();

    // Новые поля из дизайна
    public ReleaseFormKind ReleaseForm { get; set; } = ReleaseFormKind.Unknown;

    public FrequencyKind Frequency { get; set; } = FrequencyKind.Daily;

    [Range(1, 365, ErrorMessage = "Интервал должен быть от 1 до 365")]
    public int Interval { get; set; } = 1;

    [Range(1, 10, ErrorMessage = "Количество приёмов в день должно быть от 1 до 10")]
    public int DosesPerDay { get; set; } = 1;
}

public class MedicationUpdateDto
{
    [Required(ErrorMessage = "Название препарата обязательно")]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(200)]
    public string ActiveIngredient { get; set; } = string.Empty;

    [Required(ErrorMessage = "Дозировка обязательна")]
    [MaxLength(50)]
    public string Dose { get; set; } = string.Empty;

    [Required(ErrorMessage = "Единица измерения обязательна")]
    [MaxLength(20)]
    public string DoseUnit { get; set; } = string.Empty;

    [Required(ErrorMessage = "Дата начала приема обязательна")]
    public DateTime StartDate { get; set; }

    public DateTime? EndDate { get; set; }
    public List<TimeOnly> IntakeTimes { get; set; } = new();

    // Новые поля из дизайна
    public ReleaseFormKind ReleaseForm { get; set; } = ReleaseFormKind.Unknown;

    public FrequencyKind Frequency { get; set; } = FrequencyKind.Daily;

    [Range(1, 365, ErrorMessage = "Интервал должен быть от 1 до 365")]
    public int Interval { get; set; } = 1;

    [Range(1, 10, ErrorMessage = "Количество приёмов в день должно быть от 1 до 10")]
    public int DosesPerDay { get; set; } = 1;
}