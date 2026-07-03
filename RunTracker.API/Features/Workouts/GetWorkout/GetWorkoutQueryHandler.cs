using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;
using RunTracker.API.Database;

namespace RunTracker.API.Features.Workouts.GetWorkout;

public class GetWorkoutQueryHandler : IRequestHandler<GetWorkoutQuery, WorkoutResponse?>
{
    private readonly AppDbContext _db;
    public GetWorkoutQueryHandler(AppDbContext db) => _db = db;

    public async Task<WorkoutResponse?> Handle(GetWorkoutQuery request, CancellationToken ct)
    {
        var workout = await _db.Workouts
            .Include(w => w.Activities)
            .AsNoTracking()
            .FirstOrDefaultAsync(w => w.Id == request.Id, ct);

        return workout?.Adapt<WorkoutResponse>();
    }
}

public class GetAllWorkoutsQueryHandler : IRequestHandler<GetAllWorkoutsQuery, IEnumerable<WorkoutResponse>>
{
    private readonly AppDbContext _db;
    public GetAllWorkoutsQueryHandler(AppDbContext db) => _db = db;

    public async Task<IEnumerable<WorkoutResponse>> Handle(GetAllWorkoutsQuery request, CancellationToken ct)
    {
        var workouts = await _db.Workouts
            .Include(w => w.Activities)
            .AsNoTracking()
            .ToListAsync(ct);

        return workouts.Adapt<IEnumerable<WorkoutResponse>>();
    }
}
