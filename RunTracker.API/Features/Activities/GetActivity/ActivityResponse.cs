namespace RunTracker.API.Features.Activities.GetActivity;

public record ActivityResponse(
    Guid Id,
    string Name,
    string Type,
    double DistanceKm,
    TimeSpan Duration,
    DateTime Date,
    string? Notes,
    Guid WorkoutId
);
