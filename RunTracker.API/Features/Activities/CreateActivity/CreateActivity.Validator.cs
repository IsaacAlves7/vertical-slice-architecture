using FluentValidation;

namespace RunTracker.API.Features.Activities.CreateActivity;

public class CreateActivityValidator : AbstractValidator<CreateActivityCommand>
{
    public CreateActivityValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Nome é obrigatório.")
            .MaximumLength(100);

        RuleFor(x => x.Type)
            .NotEmpty().WithMessage("Tipo é obrigatório.")
            .Must(t => new[] { "Run", "Walk", "Cycle" }.Contains(t))
            .WithMessage("Tipo deve ser: Run, Walk ou Cycle.");

        RuleFor(x => x.DistanceKm)
            .GreaterThan(0).WithMessage("Distância deve ser maior que zero.");

        RuleFor(x => x.Duration)
            .GreaterThan(TimeSpan.Zero).WithMessage("Duração deve ser maior que zero.");

        RuleFor(x => x.Date)
            .NotEmpty().WithMessage("Data é obrigatória.")
            .LessThanOrEqualTo(DateTime.UtcNow).WithMessage("Data não pode ser futura.");

        RuleFor(x => x.WorkoutId)
            .NotEmpty().WithMessage("WorkoutId é obrigatório.");
    }
}
