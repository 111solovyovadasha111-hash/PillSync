using PillSync.Ai;
using PillSync.Models;

namespace PillSync.Api.Services;

public record MealTimes(int Breakfast = 8 * 60, int Lunch = 13 * 60, int Dinner = 19 * 60);

// Планировщик приёмов без ИИ
public static class IntakePlanner
{
    public const int InteractionGap = 120;  // минут между препаратами из одного взаимодействия
    public const int SameDrugGap = 30;      // минут между дозами одного препарата
    private const int Budget = 100_000;     // предел перебора
    private const int MealWindow = 30;      // минут до и после приёма пищи
    private const int DayStart = 8 * 60;    // начало окна для свободных приёмов
    private const int DayEnd = 22 * 60;     // конец окна
    private const int Step = 30;            // шаг сетки

    private static bool InMealWindow(int minute, int[] meals) =>
        meals.Any(meal => Math.Abs(minute - meal) < MealWindow);

    public sealed record Dose(string Medication, string Time, string Instruction);
    public sealed record Plan(IReadOnlyList<Dose> Doses, IReadOnlyList<string> AsNeeded, bool AllConstraintsMet);
    private sealed record Slot(string Name, string Key, IReadOnlyList<(int Min, string Text)> Options);

    public static Plan Build(
        IReadOnlyList<MedicationInput> meds, IReadOnlyList<DrugInteraction> interactions, MealTimes? meals = null)
    {
        meals ??= new MealTimes();

        // тип "по необходимости" не попадает в сетку времени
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

            // Страховка: основной путь проверяет это в контроллере и возвращает 400
            if (settings.DosesPerDay is < 1 or > 4)
                throw new ArgumentOutOfRangeException(nameof(meds),
                    "Приёмов в день: от 1 до 4. Проверьте запрос до вызова планировщика.");

            var options = Options(settings, meals);
            for (var k = 0; k < settings.DosesPerDay; k++)
                slots.Add(new Slot(m.Name, Key(m.Name), options));
        }

        // Сначала самые ограниченные по вариантам: так перебор короче
        slots = slots.OrderBy(x => x.Options.Count).ToList();

        var chosen = new int[slots.Count];
        var budget = Budget;
        if (!Solve(slots, 0, chosen, conflicts, ref budget))
            Greedy(slots, chosen, conflicts);

        var total = 0;
        for (var i = 0; i < slots.Count; i++)
            total += Violations(slots, i, chosen[i], chosen, conflicts, i);

        var doses = slots
            .Select((s, i) => new Dose(s.Name, Hhmm(s.Options[chosen[i]].Min), s.Options[chosen[i]].Text))
            .OrderBy(d => d.Time, StringComparer.Ordinal)
            .ToList();

        return new Plan(doses, asNeeded, total == 0);
    }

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

    // Сколько уже назначенных приёмов (с индексом < upto) нарушают разнос с вариантом option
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

            // Свободные варианты: точки распределяем по дню, а не берём с 08:00 подряд
            MealRelation.Independent => ByTargets(Grid("независимо от еды"), s.DosesPerDay),
            MealRelation.BeforeOrAfterMeal => ByTargets(
                Grid("до или после еды, не во время еды")
                    .Where(o => !InMealWindow(o.Min, meals))
                    .ToList(),
                s.DosesPerDay),
            _ => ByTargets(Grid("уточните, как принимать относительно еды"), s.DosesPerDay),
        };

        list = list.Where(o => o.Min is >= 0 and < 1440).ToList();

        // приёмов больше, чем подходящих точек -> добавляем сетку
        if (list.Count < s.DosesPerDay)
            list.AddRange(ByTargets(Grid("уточните время приёма с врачом"), s.DosesPerDay));

        return list;
    }

    // Равномерные точки для count приёмов в окне [DayStart, DayEnd], округление до 30 минут.
    // Для 5 приёмов: 08:00, 11:00, 14:30, 17:30, 21:00.
    private static List<int> SpreadTargets(int count)
    {
        if (count <= 1) return [(DayStart + DayEnd) / 2 / Step * Step];

        var span = DayEnd - DayStart;
        return Enumerable.Range(0, count)
            .Select(i => (DayStart + span * i / (count - 1)) / Step * Step)
            .Distinct()
            .ToList();
    }

    // Сортирует варианты по близости к равномерным точкам. Ничего не удаляет.
    // Solve берёт первый подходящий вариант, поэтому порядок задаёт распределение.
    private static List<(int Min, string Text)> ByTargets(List<(int Min, string Text)> grid, int count)
    {
        var targets = SpreadTargets(count);
        return grid.OrderBy(o => targets.Min(t => Math.Abs(o.Min - t))).ToList();
    }

    private static List<(int Min, string Text)> Grid(string text)
    {
        var r = new List<(int Min, string Text)>();
        for (var t = DayStart; t <= DayEnd; t += Step) r.Add((t, text));
        return r;
    }

    //private static IntakeSettings Intake(MedicationInput m)
    //    => m.Intake ?? IntakeSettings.Default;
    private static IntakeSettings Intake(MedicationInput m) // временная замена чтобы не было ошибки
        => IntakeSettings.Default;

    private static string Key(string name) => name.Trim().ToLowerInvariant();

    private static string Hhmm(int min) => $"{min / 60:00}:{min % 60:00}";
}