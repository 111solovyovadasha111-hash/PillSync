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
        var message = new MimeMessage();

        message.From.Add(
            new MailboxAddress(_options.FromName, _options.FromEmail));

        message.To.Add(MailboxAddress.Parse(email));
        message.Subject = "Код регистрации PillSync";

        message.Body = new TextPart("plain")
        {
            Text =
                $"Ваш код регистрации: {code}\n" +
                "Он действует 10 минут. Никому не сообщайте этот код."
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