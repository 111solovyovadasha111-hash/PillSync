using FluentValidation;
using PillSync.DTO;

namespace PillSync.Api.Validators;

/// <summary>
/// Валидатор для DTO отправки кода регистрации.
/// </summary>
public class SendRegistrationCodeDtoValidator : AbstractValidator<SendRegistrationCodeDto>
{
    public SendRegistrationCodeDtoValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email обязателен")
            .EmailAddress().WithMessage("Некорректный формат Email")
            .MaximumLength(256).WithMessage("Email не должен превышать 256 символов");
    }
}

/// <summary>
/// Валидатор для DTO регистрации пользователя.
/// </summary>
public class RegisterDtoValidator : AbstractValidator<RegisterDto>
{
    public RegisterDtoValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email обязателен")
            .EmailAddress().WithMessage("Некорректный формат Email")
            .MaximumLength(256).WithMessage("Email не должен превышать 256 символов");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Пароль обязателен");

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Код обязателен")
            .Matches(@"^\d{5}$").WithMessage("Код должен состоять ровно из 5 цифр");
    }
}

/// <summary>
/// Валидатор для DTO входа в систему.
/// </summary>
public class LoginDtoValidator : AbstractValidator<LoginDto>
{
    public LoginDtoValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email обязателен")
            .EmailAddress().WithMessage("Некорректный формат Email");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Пароль обязателен");
    }
}