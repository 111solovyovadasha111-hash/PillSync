using FluentValidation;
using PillSync.DTO;

namespace PillSync.Api.Validators;

public class UserProfileDtoValidator : AbstractValidator<UserProfileDto>
{
    public UserProfileDtoValidator()
    {
        RuleFor(x => x.FullName)
            .MaximumLength(100).WithMessage("Имя не должно превышать 100 символов");

        RuleFor(x => x.Age)
            .InclusiveBetween(0, 120).WithMessage("Возраст должен быть от 0 до 120 лет");

        RuleFor(x => x.Weight)
            .InclusiveBetween(0, 500).WithMessage("Вес должен быть от 0 до 500 кг");
    }
}