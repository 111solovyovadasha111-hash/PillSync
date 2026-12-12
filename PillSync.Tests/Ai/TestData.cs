using PillSync.DTO;
using PillSync.Models;

namespace PillSync.Tests.Ai;

public static class TestData
{
    public static MedicationInput Med(string name = "Препарат", string? ingredient = null,
        ReleaseFormKind form = ReleaseFormKind.Tablet)
        => new(
            Name: name,
            ActiveIngredient: ingredient ?? string.Empty,
            Dose: "10",      
            DoseUnit: "мг",        
            Intake: null,           
            ReleaseForm: form
        );
}