namespace PillSync.Api.Services;

public class SmtpOptions
{
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 587;
    public string UserName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FromEmail { get; set; } = string.Empty;
    public string FromName { get; set; } = "PillSync";

    // По умолчанию STARTTLS включён.
    // У тестового Mailpit TLS не используется.
    public bool UseStartTls { get; set; } = true;

    // По умолчанию SMTP-аутентификация включена.
    // Тестовый Mailpit принимает письма без неё.
    public bool UseAuthentication { get; set; } = true;

    // true: SSL/TLS устанавливается сразу при подключении, обычно порт 465.
    // Если false и UseStartTls=true, используется STARTTLS, обычно порт 587.
    public bool UseSslOnConnect { get; set; }
}