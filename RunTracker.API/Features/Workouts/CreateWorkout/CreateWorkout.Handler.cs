using Mapster;
using MediatR;
using RunTracker.API.Database;
using RunTracker.API.Database.Entities;

namespace RunTracker.API.Features.Workouts.CreateWorkout;

public class CreateWorkoutHandler : IRequestHandler<CreateWorkoutCommand, Guid>
{
    private readonly AppDbContext _db;
    public CreateWorkoutHandler(AppDbContext db) => _db = db;

    public async Task<Guid> Handle(CreateWorkoutCommand request, CancellationToken ct)
    {
        var workout = request.Adapt<Workout>();
        _db.Workouts.Add(workout);
        await _db.SaveChangesAsync(ct);
        return workout.Id;
    }
}
