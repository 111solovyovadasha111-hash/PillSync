namespace PillSync.Api.Models.Dtos;

public class DoseEventDto
{
    public int Id { get; set; }
    public DateTime ScheduledAt { get; set; }
    public string Status { get; set; } = string.Empty; // Pending, Taken, Missed, Overdue
    public string MedicationName { get; set; } = string.Empty;
    public string Dose { get; set; } = string.Empty;
}