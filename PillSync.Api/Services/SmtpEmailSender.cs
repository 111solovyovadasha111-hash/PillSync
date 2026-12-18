using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace PillSync.Api.Services;

public class SmtpEmailSender : IEmailSender
{
    private readonly SmtpOptions _options;

    public SmtpEmailSender(IOptions<SmtpOptions> options)
    {
        _options = options.Value;
    }

    public async Task SendRegistrationCodeAsync(string email, string code)
    {
        // ДЛЯ (светы)РАЗРАБОТКИ: просто выводим код в терминал, не мучая SMTP
        //Console.ForegroundColor = ConsoleColor.Green;
        //Console.WriteLine($"\n========================================");
        //Console.WriteLine($"[DEV EMAIL] Код для {email}: >>> {code} <<<");
        //Console.WriteLine($"========================================\n");
        //Console.ResetColor();

        //return; // Выходим сразу, не подключаясь к MailKit
        
        var message = new MimeMessage();

        message.From.Add(
            new MailboxAddress(_options.FromName, _options.FromEmail));

        message.To.Add(MailboxAddress.Parse(email));
        message.Subject = "��� ����������� PillSync";

        message.Body = new TextPart("plain")
        {
            Text =
                $"��� ��� �����������: {code}\n" +
                "�� ��������� 10 �����. ������ �� ��������� ���� ���."
        };

        var socketOptions = _options.UseSslOnConnect
            ? SecureSocketOptions.SslOnConnect
            : _options.UseStartTls
                ? SecureSocketOptions.StartTls
                : SecureSocketOptions.None;

        using var client = new MailKit.Net.Smtp.SmtpClient();

        await client.ConnectAsync(
            _options.Host,
            _options.Port,
            socketOptions);

        if (_options.UseAuthentication)
        {
            await client.AuthenticateAsync(
                _options.UserName,
                _options.Password);
        }

        await client.SendAsync(message);
        await client.DisconnectAsync(true);
    }
}