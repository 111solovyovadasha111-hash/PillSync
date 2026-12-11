using PillSync.Api.Ai.Dto;
using PillSync.Api.Models;

namespace PillSync.Tests.Ai;

public static class TestData
{
    // Если конструктор MedicationInput другой, поправьте только эту строку.
    public static MedicationInput Med(string name = "Препарат", string? ingredient = null,
        ReleaseFormKind form = ReleaseFormKind.Tablet, string dose = "10")
        => new(name, ingredient, dose, "мг", null, form);
}