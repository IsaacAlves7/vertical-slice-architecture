using Mapster;
using MediatR;
using RunTracker.API.Database;
using RunTracker.API.Database.Entities;

namespace RunTracker.API.Features.Activities.CreateActivity;

public class CreateActivityHandler : IRequestHandler<CreateActivityCommand, Guid>
{
    private readonly AppDbContext _db;
    public CreateActivityHandler(AppDbContext db) => _db = db;

    public async Task<Guid> Handle(CreateActivityCommand request, CancellationToken ct)
    {
        var activity = request.Adapt<Activity>();
        _db.Activities.Add(activity);
        await _db.SaveChangesAsync(ct);
        return activity.Id;
    }
}
