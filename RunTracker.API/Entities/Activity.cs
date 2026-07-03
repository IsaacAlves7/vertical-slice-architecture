namespace RunTracker.API.Database.Entities;

public class Activity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty; // Run, Walk, Cycle
    public double DistanceKm { get; set; }
    public TimeSpan Duration { get; set; }
    public DateTime Date { get; set; }
    public string? Notes { get; set; }
    public Guid WorkoutId { get; set; }
    public Workout Workout { get; set; } = null!;
}
