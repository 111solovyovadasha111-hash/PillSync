using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace PillSync.Models;

/// <summary>
/// Пользователь приложения (расширяет стандартный IdentityUser).
/// </summary>
public class AppUser : IdentityUser
{
    /// <summary>Полное имя пользователя.</summary>
    public string? FullName { get; set; }

    /// <summary>Возраст пользователя.</summary>
    public int? Age { get; set; }

    /// <summary>Пол пользователя ("Male", "Female").</summary>
    public string? Gender { get; set; }

    /// <summary>Вес пользователя в кг.</summary>
    public double? Weight { get; set; }

    /// <summary>Список хронических заболеваний.</summary>
    public List<string> ChronicDiseases { get; set; } = new List<string>();

    /// <summary>Флаг, включены ли напоминания о приеме.</summary>
    public bool RemindersEnabled { get; set; } = true;
}