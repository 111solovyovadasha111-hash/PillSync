namespace PillSync.DTO;

/// <summary>
/// DTO для настроек профиля пользователя.
/// </summary>
public class UserProfileDto
{
    /// <summary>Полное имя пользователя.</summary>
    public string? FullName { get; set; }

    /// <summary>Возраст пользователя.</summary>
    public int? Age { get; set; }

    /// <summary>Пол пользователя (Male, Female).</summary>
    public string? Gender { get; set; }

    /// <summary>Вес пользователя в кг.</summary>
    public double? Weight { get; set; }

    /// <summary>Список хронических заболеваний.</summary>
    public List<string> ChronicDiseases { get; set; } = new();

    /// <summary>Флаг, включены ли напоминания о приеме.</summary>
    public bool RemindersEnabled { get; set; } = true;
}