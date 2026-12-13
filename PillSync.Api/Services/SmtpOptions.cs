namespace PillSync.Api.Services;

public class SmtpOptions
{
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 587;
    public string UserName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FromEmail { get; set; } = string.Empty;
    public string FromName { get; set; } = "PillSync";

    /// <summary>
    /// Определяет, использовать ли STARTTLS после подключения.
    /// По умолчанию включено.
    /// </summary>
    public bool UseStartTls { get; set; } = true;

    /// <summary>
    /// Определяет, выполнять ли SMTP-аутентификацию.
    /// По умолчанию включено.
    /// </summary>
    public bool UseAuthentication { get; set; } = true;

    /// <summary>
    /// Определяет, устанавливать ли SSL/TLS сразу при подключении.
    /// Обычно используется с портом 465.
    /// </summary>
    /// <remarks>
    /// Если значение false, способ защиты соединения определяется параметром UseStartTls.
    /// </remarks>
    public bool UseSslOnConnect { get; set; }
}