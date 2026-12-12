using PillSync.Ai;
using PillSync.Models;

namespace PillSync.Tests.Ai;

public static class TestData
{
    // Если конструктор MedicationInput другой, поправьте только эту строку.
    public static MedicationInput Med(string name = "Препарат", string? ingredient = null,
        ReleaseFormKind form = ReleaseFormKind.Tablet)
        => new(name, ingredient, form);
}