using DotNet.Testcontainers.Builders;
using Microsoft.Extensions.Options;
using NUnit.Framework;
using PillSync.Api.Services;
using System;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;

namespace PillSync.Tests;

[TestFixture]
[Category("Integration")]
[NonParallelizable]
public sealed class SmtpEmailSenderTests
{
    private const int SmtpContainerPort = 1025;
    private const int WebContainerPort = 8025;

    private readonly IContainer _mailpit =
        new ContainerBuilder()
            .WithImage("axllent/mailpit:v1.27.8")
            .WithPortBinding(SmtpContainerPort, true)
            .WithPortBinding(WebContainerPort, true)
            .Build();

    private HttpClient? _mailpitApi;

    [OneTimeSetUp]
    public async Task StartMailpitAsync()
    {
        await _mailpit.StartAsync();

        var apiPort = _mailpit.GetMappedPublicPort(WebContainerPort);
        var apiAddress = new Uri(
            $"http://{_mailpit.Hostname}:{apiPort}");

        _mailpitApi = new HttpClient
        {
            BaseAddress = apiAddress,
            Timeout = TimeSpan.FromSeconds(3)
        };

        await WaitForApiAsync();
    }

    [OneTimeTearDown]
    public async Task StopMailpitAsync()
    {
        _mailpitApi?.Dispose();
        await _mailpit.DisposeAsync();
    }

    [Test]
    public async Task SendRegistrationCodeAsync_SendsExpectedMessageToMailpit()
    {
        var recipient = $"test-{Guid.NewGuid():N}@example.test";
        const string code = "04217";
        const string fromEmail = "noreply@pillsync.test";
        const string fromName = "PillSync Test";

        var smtpPort = _mailpit.GetMappedPublicPort(SmtpContainerPort);

        var options = Options.Create(new SmtpOptions
        {
            Host = _mailpit.Hostname,
            Port = smtpPort,
            FromEmail = fromEmail,
            FromName = fromName,

            // Только настройки тестового контейнера:
            UseStartTls = false,
            UseSslOnConnect = false,
            UseAuthentication = false
        });

        var sender = new SmtpEmailSender(options);

        // Здесь выполняется настоящий SMTP-вызов через MailKit.
        await sender.SendRegistrationCodeAsync(recipient, code);

        using var document = await WaitForMessageAsync();

        var messages = FindPropertyIgnoreCase(
            document.RootElement,
            "messages");

        Assert.That(messages.GetArrayLength(), Is.EqualTo(1));

        var message = messages[0];

        Assert.That(
            GetStringProperty(message, "Subject"),
            Is.EqualTo("Код регистрации PillSync"));

        var from = FindPropertyIgnoreCase(message, "From");

        Assert.That(
            GetStringProperty(from, "Address"),
            Is.EqualTo(fromEmail));

        Assert.That(
            GetStringProperty(from, "Name"),
            Is.EqualTo(fromName));

        var recipients = FindPropertyIgnoreCase(message, "To");

        var recipientWasFound = recipients
            .EnumerateArray()
            .Any(item => string.Equals(
                GetStringProperty(item, "Address"),
                recipient,
                StringComparison.OrdinalIgnoreCase));

        Assert.That(
            recipientWasFound,
            Is.True,
            "Mailpit должен получить письмо для указанного адресата.");

        var snippet = GetStringProperty(message, "Snippet");

        Assert.That(snippet, Does.Contain("Ваш код регистрации"));
        Assert.That(snippet, Does.Contain(code));
    }

    private async Task WaitForApiAsync()
    {
        Exception? lastError = null;

        for (var attempt = 0; attempt < 40; attempt++)
        {
            try
            {
                using var response =
                    await _mailpitApi!.GetAsync("/api/v1/messages");

                if (response.IsSuccessStatusCode)
                    return;

                lastError = new HttpRequestException(
                    $"Mailpit API вернул статус {(int)response.StatusCode}.");
            }
            catch (HttpRequestException exception)
            {
                lastError = exception;
            }
            catch (TaskCanceledException exception)
            {
                lastError = exception;
            }

            await Task.Delay(250);
        }

        throw new TimeoutException(
            "Mailpit API не запустился вовремя.",
            lastError);
    }

    private async Task<JsonDocument> WaitForMessageAsync()
    {
        for (var attempt = 0; attempt < 40; attempt++)
        {
            using var response =
                await _mailpitApi!.GetAsync("/api/v1/messages");

            response.EnsureSuccessStatusCode();

            var document = JsonDocument.Parse(
                await response.Content.ReadAsStringAsync());

            var messages = FindPropertyIgnoreCase(
                document.RootElement,
                "messages");

            if (messages.GetArrayLength() > 0)
                return document;

            document.Dispose();
            await Task.Delay(250);
        }

        throw new TimeoutException(
            "Mailpit не получил ожидаемое письмо.");
    }

    private static JsonElement FindPropertyIgnoreCase(
        JsonElement element,
        string propertyName)
    {
        foreach (var property in element.EnumerateObject())
        {
            if (string.Equals(
                    property.Name,
                    propertyName,
                    StringComparison.OrdinalIgnoreCase))
            {
                return property.Value;
            }
        }

        throw new InvalidOperationException(
            $"В ответе Mailpit нет свойства '{propertyName}'.");
    }

    private static string GetStringProperty(
        JsonElement element,
        string propertyName)
    {
        var property = FindPropertyIgnoreCase(element, propertyName);

        return property.GetString()
            ?? throw new InvalidOperationException(
                $"Свойство '{propertyName}' не содержит строку.");
    }
}