namespace RunTracker.API.Features.Workouts.GetWorkout;

public record ActivitySummary(
    Guid Id,
    string Name,
    string Type,
    double DistanceKm,
    TimeSpan Duration,
    DateTime Date
);

public record WorkoutResponse(
    Guid Id,
    string Title,
    string? Description,
    DateTime CreatedAt,
    IEnumerable<ActivitySummary> Activities
);
