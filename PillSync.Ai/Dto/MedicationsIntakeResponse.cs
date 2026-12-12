namespace PillSync.Ai;
public record MedicationsIntakeResponse(IReadOnlyList<MedicationIntakeInfo> Medications)
{
    public string Disclaimer => AiTexts.Disclaimer;
}