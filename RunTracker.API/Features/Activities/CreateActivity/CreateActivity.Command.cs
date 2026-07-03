using MediatR;

namespace RunTracker.API.Features.Activities.CreateActivity;

public record CreateActivityCommand(
    string Name,
    string Type,
    double DistanceKm,
    TimeSpan Duration,
    DateTime Date,
    string? Notes,
    Guid WorkoutId
) : IRequest<Guid>;
