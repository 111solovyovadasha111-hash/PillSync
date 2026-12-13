using PillSync.DTO;
using PillSync.Models;

namespace PillSync.Api.Services;

/// <summary>
/// Времена приема пищи по умолчанию (в минутах от полуночи).
/// </summary>
public record MealTimes(int Breakfast = 8 * 60, int Lunch = 13 * 60, int Dinner = 19 * 60);

/// <summary>
/// Планировщик приёмов препаратов (алгоритм без ИИ).
/// </summary>
public static class IntakePlanner
{
    /// <summary>
    /// Минимальный интервал между препаратами из одного взаимодействия (в минутах).
    /// </summary>
    public const int InteractionGap = 120;

    /// <summary>
    /// Минимальный интервал между дозами одного препарата (в минутах).
    /// </summary>
    public const int SameDrugGap = 30;

    /// <summary>
    /// Предел перебора вариантов (защита от бесконечного цикла).
    /// </summary>
    private const int Budget = 100_000;

    /// <summary>
    /// Одна доза препарата в расписании.
    /// </summary>
    /// <param name="Medication">Название препарата.</param>
    /// <param name="Time">Время приема в формате "ЧЧ:ММ".</param>
    /// <param name="Instruction">Инструкция (например, "во время еды").</param>
    public record Dose(string Medication, string Time, string Instruction);

    /// <summary>
    /// Результат работы планировщика.
    /// </summary>
    /// <param name="Doses">Список доз с временем приема.</param>
    /// <param name="AsNeeded">Препараты "по необходимости".</param>
    /// <param name="AllConstraintsMet">Удалось ли соблюсти все ограничения.</param>
    public record Plan(IReadOnlyList<Dose> Doses, IReadOnlyList<string> AsNeeded, bool AllConstraintsMet);

    private record Slot(string Name, string Key, IReadOnlyList<(int Min, string Text)> Options);

    /// <summary>
    /// Строит план приема препаратов с учетом взаимодействий и приема пищи.
    /// </summary>
    /// <param name="meds">Список препаратов.</param>
    /// <param name="interactions">Список конфликтов между препаратами.</param>
    /// <param name="meals">Время приема пищи (по умолчанию 8:00, 13:00, 19:00).</param>
    /// <returns>Готовый план приема.</returns>
    public static Plan Build(
        IReadOnlyList<MedicationInput> meds, IReadOnlyList<DrugInteraction> interactions, MealTimes? meals = null)
    {
        meals ??= new MealTimes();

        var asNeeded = meds.Where(m => Intake(m).Frequency == FrequencyKind.AsNeeded)
                           .Select(m => m.Name).ToList();

        var conflicts = new HashSet<(string, string)>();
        foreach (var i in interactions)
        {
            conflicts.Add((Key(i.DrugA), Key(i.DrugB)));
            conflicts.Add((Key(i.DrugB), Key(i.DrugA)));
        }

        var slots = new List<Slot>();
        foreach (var m in meds.Where(m => Intake(m).Frequency != FrequencyKind.AsNeeded))
        {
            var settings = Intake(m);

            if (settings.DosesPerDay is < 1 or > 4)
                throw new ArgumentOutOfRangeException(nameof(meds),
                    "Приёмов в день: от 1 до 4. Проверьте запрос до вызова планировщика.");

            var options = Options(settings, meals);
            for (var k = 0; k < settings.DosesPerDay; k++)
                slots.Add(new Slot(m.Name, Key(m.Name), options));
        }

        slots = slots.OrderBy(x => x.Options.Count).ToList();

        var chosen = new int[slots.Count];
        var budget = Budget;
        if (!Solve(slots, 0, chosen, conflicts, ref budget))
            Greedy(slots, chosen, conflicts);

        var total = 0;
        for (var i = 0; i < slots.Count; i++)
            total += Violations(slots, i, chosen[i], chosen, conflicts, i);

        var doses = slots
            .Select((s, i) => new Dose(s.Name, TimeHelper.ToHoursMinutes(s.Options[chosen[i]].Min), s.Options[chosen[i]].Text))
            .OrderBy(d => d.Time, StringComparer.Ordinal)
            .ToList();

        return new Plan(doses, asNeeded, total == 0);
    }

    /// <summary>
    /// Рекурсивный перебор вариантов с ограничением количества попыток.
    /// </summary>
    private static bool Solve(
        List<Slot> s, int i, int[] chosen, HashSet<(string, string)> conflicts, ref int budget)
    {
        if (i == s.Count) return true;

        for (var o = 0; o < s[i].Options.Count; o++)
        {
            if (--budget < 0) return false;
            if (Violations(s, i, o, chosen, conflicts, i) > 0) continue;

            chosen[i] = o;
            if (Solve(s, i + 1, chosen, conflicts, ref budget)) return true;
        }
        return false;
    }

    /// <summary>
    /// Жадный алгоритм (если перебор не уложился в бюджет).
    /// </summary>
    private static void Greedy(List<Slot> s, int[] chosen, HashSet<(string, string)> conflicts)
    {
        for (var i = 0; i < s.Count; i++)
        {
            var best = 0;
            var bestV = int.MaxValue;
            for (var o = 0; o < s[i].Options.Count; o++)
            {
                var v = Violations(s, i, o, chosen, conflicts, i);
                if (v < bestV) { best = o; bestV = v; }
            }
            chosen[i] = best;
        }
    }

    /// <summary>
    /// Считает количество нарушений (конфликтов) для выбранного варианта.
    /// </summary>
    private static int Violations(
        List<Slot> s, int i, int option, int[] chosen, HashSet<(string, string)> conflicts, int upto)
    {
        var t = s[i].Options[option].Min;
        var v = 0;
        for (var j = 0; j < upto; j++)
        {
            var need = s[i].Key == s[j].Key ? SameDrugGap
                     : conflicts.Contains((s[i].Key, s[j].Key)) ? InteractionGap
                     : 0;
            if (need > 0 && Math.Abs(t - s[j].Options[chosen[j]].Min) < need) v++;
        }
        return v;
    }

    /// <summary>
    /// Формирует варианты времени приема в зависимости от отношения к еде.
    /// </summary>
    private static List<(int Min, string Text)> Options(IntakeSettings s, MealTimes m)
    {
        var meals = new[] { m.Breakfast, m.Lunch, m.Dinner };

        List<(int Min, string Text)> list = s.Meal switch
        {
            MealRelation.WithMeal => meals.Select(t => (Min: t, Text: "во время еды")).ToList(),
            MealRelation.BeforeMeal => meals.Select(t =>
                (Min: t - s.OffsetMinutes, Text: $"за {s.OffsetMinutes} мин до еды")).ToList(),
            MealRelation.AfterMeal => meals.Select(t =>
                (Min: t + s.OffsetMinutes, Text: $"через {s.OffsetMinutes} мин после еды")).ToList(),
            MealRelation.Fasting => meals.Select(t =>
                (Min: t - 30, Text: "натощак")).ToList(),
            MealRelation.Independent => ByTargets(TimeHelper.Grid("независимо от еды"), s.DosesPerDay),
            MealRelation.BeforeOrAfterMeal => ByTargets(
                TimeHelper.Grid("до или после еды, не во время еды")
                    .Where(o => !TimeHelper.InMealWindow(o.Min, meals))
                    .ToList(),
                s.DosesPerDay),
            _ => ByTargets(TimeHelper.Grid("уточните, как принимать относительно еды"), s.DosesPerDay),
        };

        list = list.Where(o => o.Min is >= 0 and < 1440).ToList();

        if (list.Count < s.DosesPerDay)
            list.AddRange(ByTargets(TimeHelper.Grid("уточните время приёма с врачом"), s.DosesPerDay));

        return list;
    }

    /// <summary>
    /// Сортирует варианты по близости к равномерным точкам.
    /// </summary>
    private static List<(int Min, string Text)> ByTargets(List<(int Min, string Text)> grid, int count)
    {
        var targets = TimeHelper.SpreadTargets(count);
        return grid.OrderBy(o => targets.Min(t => Math.Abs(o.Min - t))).ToList();
    }

    private static IntakeSettings Intake(MedicationInput m)
        => m.Intake ?? IntakeSettings.Default;

    private static string Key(string name) => name.Trim().ToLowerInvariant();
}