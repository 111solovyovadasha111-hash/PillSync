using PillSync.Models;

namespace PillSync.DTO;

public record MedicationInput(
    string Name,
    string ActiveIngredient,
    string Dose,
    string DoseUnit,
    IntakeSettings? Intake,
    ReleaseFormKind ReleaseForm = ReleaseFormKind.Unknown
);
