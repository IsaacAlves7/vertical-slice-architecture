using Carter;
using FluentValidation;
using MediatR;

namespace RunTracker.API.Features.Activities.CreateActivity;

public class CreateActivityEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/activities", async (
            CreateActivityCommand command,
            IMediator mediator,
            IValidator<CreateActivityCommand> validator) =>
        {
            var validation = await validator.ValidateAsync(command);
            if (!validation.IsValid)
                return Results.ValidationProblem(validation.ToDictionary());

            var id = await mediator.Send(command);
            return Results.Created($"/api/activities/{id}", new { id });
        })
        .WithTags("Activities")
        .WithName("CreateActivity")
        .WithSummary("Cria uma nova atividade");
    }
}
