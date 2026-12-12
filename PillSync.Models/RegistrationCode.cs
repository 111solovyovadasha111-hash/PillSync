namespace PillSync.Models;

/// <summary>
/// Код подтверждения для регистрации пользователя.
/// </summary>
public class RegistrationCode
{
    /// <summary>Уникальный идентификатор кода.</summary>
    public int Id { get; set; }

    /// <summary>Нормализованный email (в верхнем регистре).</summary>
    public string NormalizedEmail { get; set; } = string.Empty;

    /// <summary>Хеш кода подтверждения.</summary>
    public string CodeHash { get; set; } = string.Empty;

    /// <summary>Время создания кода (UTC).</summary>
    public DateTime CreatedAtUtc { get; set; }

    /// <summary>Время последней отправки кода (UTC).</summary>
    public DateTime LastSentAtUtc { get; set; }

    /// <summary>Время истечения срока действия кода (UTC).</summary>
    public DateTime ExpiresAtUtc { get; set; }

    /// <summary>Количество неудачных попыток ввода.</summary>
    public int FailedAttempts { get; set; }

    /// <summary>Флаг, был ли код уже использован.</summary>
    public bool IsUsed { get; set; }
}