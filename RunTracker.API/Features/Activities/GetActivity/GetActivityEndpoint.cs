using Carter;
using MediatR;

namespace RunTracker.API.Features.Activities.GetActivity;

public class GetActivityEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/activities").WithTags("Activities");

        group.MapGet("/", async (IMediator mediator) =>
        {
            var result = await mediator.Send(new GetAllActivitiesQuery());
            return Results.Ok(result);
        })
        .WithName("GetAllActivities")
        .WithSummary("Lista todas as atividades");

        group.MapGet("/{id:guid}", async (Guid id, IMediator mediator) =>
        {
            var result = await mediator.Send(new GetActivityQuery(id));
            return result is null ? Results.NotFound() : Results.Ok(result);
        })
        .WithName("GetActivityById")
        .WithSummary("Busca uma atividade pelo Id");
    }
}
