using Carter;
using FluentValidation;
using MediatR;

namespace RunTracker.API.Features.Workouts.CreateWorkout;

public class CreateWorkoutEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/workouts", async (
            CreateWorkoutCommand command,
            IMediator mediator,
            IValidator<CreateWorkoutCommand> validator) =>
        {
            var validation = await validator.ValidateAsync(command);
            if (!validation.IsValid)
                return Results.ValidationProblem(validation.ToDictionary());

            var id = await mediator.Send(command);
            return Results.Created($"/api/workouts/{id}", new { id });
        })
        .WithTags("Workouts")
        .WithName("CreateWorkout")
        .WithSummary("Cria um novo workout");
    }
}
