using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace PillSync.Api.Models;

public class AppUser : IdentityUser
{
    [NotMapped]
    public string? FullName { get; set; }
    [NotMapped]
    public int? Age { get; set; }
    [NotMapped]
    public string? Gender { get; set; } // пол "Male", "Female"
    [NotMapped]
    public double? Weight { get; set; } // вес в кг
    [NotMapped]
    public List<string> ChronicDiseases { get; set; } = new List<string>(); // Список хронических заболеваний
    [NotMapped]
    public bool RemindersEnabled { get; set; } = true; // Тумблер "Напоминание о приеме"
}