using FluentValidation;
using Greenhouse.Services.DTOs;

namespace Greenhouse.API.Validators;

public sealed class CreateDeviceRequestValidator : AbstractValidator<CreateDeviceRequest>
{
    public CreateDeviceRequestValidator()
    {
        RuleFor(r => r.Name)
            .NotEmpty().WithMessage("Назва пристрою є обов'язковою.")
            .MaximumLength(100).WithMessage("Назва пристрою не може перевищувати 100 символів.");
        RuleFor(r => r.Type).IsInEnum().WithMessage("Вказано недопустимий тип пристрою.");
        RuleFor(r => r.Location).MaximumLength(100);
        RuleFor(r => r.Temperature)
            .InclusiveBetween(-50, 100).When(r => r.Temperature.HasValue)
            .WithMessage("Температура має бути в діапазоні від -50 до 100.");
        RuleFor(r => r.Humidity)
            .InclusiveBetween(0, 100).When(r => r.Humidity.HasValue)
            .WithMessage("Вологість має бути в діапазоні від 0 до 100.");
        // правило для кількох полів: показники передаються парою
        RuleFor(r => r).Must(r => r.Temperature.HasValue == r.Humidity.HasValue)
            .WithName("Reading").WithMessage("Температуру та вологість потрібно передавати разом.");
    }
}

public sealed class UpdateDeviceRequestValidator : AbstractValidator<UpdateDeviceRequest>
{
    public UpdateDeviceRequestValidator()
    {
        RuleFor(r => r.Name)
            .NotEmpty().WithMessage("Назва пристрою є обов'язковою.")
            .MaximumLength(100).WithMessage("Назва пристрою не може перевищувати 100 символів.");
        RuleFor(r => r.Type).IsInEnum().WithMessage("Вказано недопустимий тип пристрою.");
        RuleFor(r => r.Temperature)
            .InclusiveBetween(-50, 100).When(r => r.Temperature.HasValue)
            .WithMessage("Температура має бути в діапазоні від -50 до 100.");
        RuleFor(r => r.Humidity)
            .InclusiveBetween(0, 100).When(r => r.Humidity.HasValue)
            .WithMessage("Вологість має бути в діапазоні від 0 до 100.");
    }
}

public sealed class SetDeviceStatusRequestValidator : AbstractValidator<SetDeviceStatusRequest>
{
    public static readonly string[] AllowedStatuses = { "Online", "Offline", "Maintenance" };

    public SetDeviceStatusRequestValidator()
    {
        RuleFor(r => r.Status)
            .NotEmpty().WithMessage("Стан пристрою є обов'язковим.")
            .Must(s => AllowedStatuses.Contains(s, StringComparer.OrdinalIgnoreCase))
            .WithMessage("Вказано недопустимий стан пристрою. Допустимі: Online, Offline, Maintenance.");
    }
}

public sealed class ReadingRequestValidator : AbstractValidator<ReadingRequest>
{
    public ReadingRequestValidator()
    {
        RuleFor(r => r.Temperature).InclusiveBetween(-50, 100).WithMessage("Температура має бути в діапазоні від -50 до 100.");
        RuleFor(r => r.Humidity).InclusiveBetween(0, 100).WithMessage("Вологість має бути в діапазоні від 0 до 100.");
    }
}
