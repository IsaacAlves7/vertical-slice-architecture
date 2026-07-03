using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;
using RunTracker.API.Database;

namespace RunTracker.API.Features.Activities.GetActivity;

public class GetActivityQueryHandler : IRequestHandler<GetActivityQuery, ActivityResponse?>
{
    private readonly AppDbContext _db;
    public GetActivityQueryHandler(AppDbContext db) => _db = db;

    public async Task<ActivityResponse?> Handle(GetActivityQuery request, CancellationToken ct)
    {
        var activity = await _db.Activities
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == request.Id, ct);

        return activity?.Adapt<ActivityResponse>();
    }
}

public class GetAllActivitiesQueryHandler : IRequestHandler<GetAllActivitiesQuery, IEnumerable<ActivityResponse>>
{
    private readonly AppDbContext _db;
    public GetAllActivitiesQueryHandler(AppDbContext db) => _db = db;

    public async Task<IEnumerable<ActivityResponse>> Handle(GetAllActivitiesQuery request, CancellationToken ct)
    {
        var activities = await _db.Activities.AsNoTracking().ToListAsync(ct);
        return activities.Adapt<IEnumerable<ActivityResponse>>();
    }
}
