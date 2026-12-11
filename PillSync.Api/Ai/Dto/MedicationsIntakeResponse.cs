namespace PillSync.Api.Ai.Dto;
public record MedicationsIntakeResponse(IReadOnlyList<MedicationIntakeInfo> Medications)
{
    public string Disclaimer => AiTexts.Disclaimer;
}