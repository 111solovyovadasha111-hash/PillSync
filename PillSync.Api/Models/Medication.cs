namespace PillSync.Api.Models;

public class Medication
{
    public int Id { get; set; }
    public string? UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ActiveIngredient { get; set; } = string.Empty;
    public string Dose { get; set; } = string.Empty;
    public string DoseUnit { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public FrequencyKind Frequency { get; set; } = FrequencyKind.Daily;
    public int Interval { get; set; } = 1;
    public int DosesPerDay { get; set; } = 1;
    public MealRelation MealRelation { get; set; } = MealRelation.Unknown;
    public int MealOffsetMinutes { get; set; }
    public List<TimeOnly> IntakeTimes { get; set; } = new();
    public ReleaseFormKind ReleaseForm { get; set; } = ReleaseFormKind.Unknown;
}

public enum ReleaseFormKind
{
    Unknown,
    Tablet,
    Injection,
    Solution, // Раствор
    Drops,
    Inhaler,
    Powder,
    Capsule
}