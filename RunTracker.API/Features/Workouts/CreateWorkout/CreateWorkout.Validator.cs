using FluentValidation;

namespace RunTracker.API.Features.Workouts.CreateWorkout;

public class CreateWorkoutValidator : AbstractValidator<CreateWorkoutCommand>
{
    public CreateWorkoutValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Título é obrigatório.")
            .MaximumLength(150);
    }
}
