using MediatR;

namespace RunTracker.API.Features.Workouts.CreateWorkout;

public record CreateWorkoutCommand(
    string Title,
    string? Description
) : IRequest<Guid>;
