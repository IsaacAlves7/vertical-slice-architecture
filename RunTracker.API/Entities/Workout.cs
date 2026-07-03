namespace RunTracker.API.Database.Entities;

public class Workout
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<Activity> Activities { get; set; } = new List<Activity>();
}
