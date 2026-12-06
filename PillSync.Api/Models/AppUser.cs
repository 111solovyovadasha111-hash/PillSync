using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace PillSync.Api.Models;

public class AppUser : IdentityUser
{
    public string? FullName { get; set; }
    public int? Age { get; set; }
    public string? Gender { get; set; } // пол "Male", "Female"
    public double? Weight { get; set; } // вес в кг
    public List<string> ChronicDiseases { get; set; } = new List<string>(); // Список хронических заболеваний
    public bool RemindersEnabled { get; set; } = true; // Тумблер "Напоминание о приеме"
}