using System.ComponentModel.DataAnnotations;

namespace PillSync.Api.Models.Dtos;

public class UserProfileDto
{
    [MaxLength(100)]
    public string? FullName { get; set; }
    
    [Range(0, 120)]
    public int? Age { get; set; }
    
    public string? Gender { get; set; } // "Male", "Female", "Other"
    
    [Range(0, 500)]
    public double? Weight { get; set; }
    
    public List<string> ChronicDiseases { get; set; } = new();
    
    public bool RemindersEnabled { get; set; } = true;
}