namespace PillSync.Api.Services;

public interface IEmailSender
{
    Task SendRegistrationCodeAsync(string email, string code);

    Task SendPasswordResetLinkAsync(string email, string resetLink);
}