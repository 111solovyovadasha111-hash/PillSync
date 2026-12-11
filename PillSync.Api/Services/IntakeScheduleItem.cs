namespace PillSync.Api.Services;
public record IntakeScheduleItem(
    string Medication,
    string TimeOfDay,      // "08:00"
    string Instruction);   // "после еды"
