using CleanArchitecture.Application.Abstractions.Caching;
using CleanArchitecture.Application.Abstractions.Repositories;
using CleanArchitecture.Application.Common.Caching;
using CleanArchitecture.Application.Common.Results;
using CleanArchitecture.Application.Features.Users.Dtos;
using CleanArchitecture.Domain.Users;
using MediatR;

namespace CleanArchitecture.Application.Features.Users.Queries.GetUsers;

public sealed class GetUsersQueryHandler
    : IRequestHandler<GetUsersQuery, Result<SuccessResponse<List<UserDto>>, ErrorResponse>>
{
    private readonly IRepository<AppUser, Guid> _users;
    private readonly ICacheService _cache;

    public GetUsersQueryHandler(IRepository<AppUser, Guid> users, ICacheService cache)
    {
        _users = users;
        _cache = cache;
    }

    public async Task<Result<SuccessResponse<List<UserDto>>, ErrorResponse>> Handle(
        GetUsersQuery request, CancellationToken cancellationToken)
    {
        var dtos = await _cache.GetOrCreateAsync(
            CacheKeys.UsersAll,
            async ct =>
            {
                var users = await _users.GetAllListAsync(ct);
                return users.Select(u => new UserDto(u.Id, u.Email)).ToList();
            },
            TimeSpan.FromMinutes(5),
            cancellationToken);

        return Result<SuccessResponse<List<UserDto>>, ErrorResponse>
            .Succeed(SuccessResponse<List<UserDto>>.Ok(dtos));
    }
}
