using MediatR;

namespace RunTracker.API.Features.Activities.GetActivity;

public record GetActivityQuery(Guid Id) : IRequest<ActivityResponse?>;
public record GetAllActivitiesQuery() : IRequest<IEnumerable<ActivityResponse>>;
