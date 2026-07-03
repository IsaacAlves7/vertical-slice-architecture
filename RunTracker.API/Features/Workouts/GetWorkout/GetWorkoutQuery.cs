using MediatR;

namespace RunTracker.API.Features.Workouts.GetWorkout;

public record GetWorkoutQuery(Guid Id) : IRequest<WorkoutResponse?>;
public record GetAllWorkoutsQuery() : IRequest<IEnumerable<WorkoutResponse>>;
