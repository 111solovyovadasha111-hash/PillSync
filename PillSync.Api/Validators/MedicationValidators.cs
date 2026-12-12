using FluentValidation;
using PillSync.DTO;

namespace PillSync.Api.Validators;

public class MedicationCreateDtoValidator : AbstractValidator<MedicationCreateDto>
{
    public MedicationCreateDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Название препарата обязательно")
            .MaximumLength(200).WithMessage("Название не должно превышать 200 символов");

        RuleFor(x => x.ActiveIngredient)
            .MaximumLength(200).WithMessage("Действующее вещество не должно превышать 200 символов");

        RuleFor(x => x.Dose)
            .NotEmpty().WithMessage("Дозировка обязательна")
            .MaximumLength(50).WithMessage("Дозировка не должна превышать 50 символов");

        RuleFor(x => x.DoseUnit)
            .NotEmpty().WithMessage("Единица измерения обязательна")
            .MaximumLength(20).WithMessage("Единица измерения не должна превышать 20 символов");

        RuleFor(x => x.StartDate)
            .NotEmpty().WithMessage("Дата начала приема обязательна");

        RuleFor(x => x.Interval)
            .InclusiveBetween(1, 365).WithMessage("Интервал должен быть от 1 до 365");

        RuleFor(x => x.DosesPerDay)
            .InclusiveBetween(1, 10).WithMessage("Количество приёмов в день должно быть от 1 до 10");
    }
}

public class MedicationUpdateDtoValidator : AbstractValidator<MedicationUpdateDto>
{
    public MedicationUpdateDtoValidator()
    {
        // Те же правила, что и для CreateDto
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Название препарата обязательно")
            .MaximumLength(200).WithMessage("Название не должно превышать 200 символов");
        
        RuleFor(x => x.ActiveIngredient)
            .MaximumLength(200).WithMessage("Действующее вещество не должно превышать 200 символов");
        
        RuleFor(x => x.Dose)
            .NotEmpty().WithMessage("Дозировка обязательна")
            .MaximumLength(50).WithMessage("Дозировка не должна превышать 50 символов");
        
        RuleFor(x => x.DoseUnit)
            .NotEmpty().WithMessage("Единица измерения обязательна")
            .MaximumLength(20).WithMessage("Единица измерения не должна превышать 20 символов");
        
        RuleFor(x => x.StartDate)
            .NotEmpty().WithMessage("Дата начала приема обязательна");
        
        RuleFor(x => x.Interval)
            .InclusiveBetween(1, 365).WithMessage("Интервал должен быть от 1 до 365");
        
        RuleFor(x => x.DosesPerDay)
            .InclusiveBetween(1, 10).WithMessage("Количество приёмов в день должно быть от 1 до 10");
    }
}