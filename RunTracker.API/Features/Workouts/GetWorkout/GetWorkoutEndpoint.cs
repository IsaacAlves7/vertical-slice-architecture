using Carter;
using MediatR;

namespace RunTracker.API.Features.Workouts.GetWorkout;

public class GetWorkoutEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/workouts").WithTags("Workouts");

        group.MapGet("/", async (IMediator mediator) =>
        {
            var result = await mediator.Send(new GetAllWorkoutsQuery());
            return Results.Ok(result);
        })
        .WithName("GetAllWorkouts")
        .WithSummary("Lista todos os workouts");

        group.MapGet("/{id:guid}", async (Guid id, IMediator mediator) =>
        {
            var result = await mediator.Send(new GetWorkoutQuery(id));
            return result is null ? Results.NotFound() : Results.Ok(result);
        })
        .WithName("GetWorkoutById")
        .WithSummary("Busca um workout pelo Id");
    }
}
