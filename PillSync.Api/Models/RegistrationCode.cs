namespace PillSync.Api.Models;

public class RegistrationCode
{
    public int Id { get; set; }
    public string NormalizedEmail { get; set; } = string.Empty;

    public string CodeHash { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; }
    public DateTime LastSentAtUtc { get; set; }
    public DateTime ExpiresAtUtc { get; set; }

    public int FailedAttempts { get; set; }
    public bool IsUsed { get; set; }
}