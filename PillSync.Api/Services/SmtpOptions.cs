namespace PillSync.Api.Services;

public class SmtpOptions
{
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 587;
    public string UserName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FromEmail { get; set; } = string.Empty;
    public string FromName { get; set; } = "PillSync";

    // false для SMTP с STARTTLS, обычно порт 587;
    // true для SSL сразу при подключении, обычно порт 465.
    public bool UseSslOnConnect { get; set; }
}