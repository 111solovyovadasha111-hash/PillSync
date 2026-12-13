namespace PillSync.Api.Services;

/// <summary>
/// Вспомогательные методы для работы со временем при планировании приема препаратов.
/// </summary>
public static class TimeHelper
{
    /// <summary>
    /// Окно до и после приема пищи (в минутах).
    /// </summary>
    private const int MealWindow = 30;

    /// <summary>
    /// Начало окна для свободных приёмов (8:00).
    /// </summary>
    private const int DayStart = 8 * 60;

    /// <summary>
    /// Конец окна для свободных приёмов (22:00).
    /// </summary>
    private const int DayEnd = 22 * 60;

    /// <summary>
    /// Шаг сетки (30 минут).
    /// </summary>
    private const int Step = 30;

    /// <summary>
    /// Проверяет, попадает ли время в окно приема пищи.
    /// </summary>
    public static bool InMealWindow(int minute, int[] meals) =>
        meals.Any(meal => Math.Abs(minute - meal) < MealWindow);

    /// <summary>
    /// Форматирует минуты в строку "ЧЧ:ММ".
    /// </summary>
    public static string ToHoursMinutes(int min) => $"{min / 60:00}:{min % 60:00}";

    /// <summary>
    /// Возвращает равномерные точки для count приёмов в окне [DayStart, DayEnd], округленные до 30 минут.
    /// </summary>
    public static List<int> SpreadTargets(int count)
    {
        if (count <= 1) return [(DayStart + DayEnd) / 2 / Step * Step];

        var span = DayEnd - DayStart;
        return Enumerable.Range(0, count)
            .Select(i => (DayStart + span * i / (count - 1)) / Step * Step)
            .Distinct()
            .ToList();
    }

    /// <summary>
    /// Создает сетку времени с заданным шагом и текстом.
    /// </summary>
    public static List<(int Min, string Text)> Grid(string text)
    {
        var r = new List<(int Min, string Text)>();
        for (var t = DayStart; t <= DayEnd; t += Step) r.Add((t, text));
        return r;
    }
}