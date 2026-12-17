using PillSync.Models;
using PillSync.DTO;

namespace PillSync.Ai;

 public static class ReleaseFormText
{
    public static string Description(ReleaseFormKind form) => form switch
    {
        ReleaseFormKind.Tablet => "таблетки",
        ReleaseFormKind.Injection => "инъекционная форма",
        ReleaseFormKind.Solution => "раствор; способ введения не указан",
        ReleaseFormKind.Drops => "капли; способ применения не указан",
        ReleaseFormKind.Inhaler => "ингаляционная форма",
        ReleaseFormKind.Powder => "порошок; способ применения не указан",
        ReleaseFormKind.Capsule => "капсулы",
        _ => "форма выпуска не указана"
    };

    public static string Ingredient(MedicationInput med) =>
        string.IsNullOrWhiteSpace(med.ActiveIngredient)
            ? med.Name.Trim()
            : med.ActiveIngredient.Trim();

    public static string Form(MedicationInput med) =>
        med.ReleaseForm.ToString();
}