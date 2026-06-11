using CleanArchitecture.Application.Abstractions.Caching;
using CleanArchitecture.Application.Abstractions.Persistence;
using CleanArchitecture.Application.Abstractions.Repositories;
using CleanArchitecture.Application.Common.Caching;
using CleanArchitecture.Application.Common.Results;
using CleanArchitecture.Domain.Users;
using MediatR;

namespace CleanArchitecture.Application.Features.Users.Commands.RegisterUser;

public sealed class RegisterUserCommandHandler
    : IRequestHandler<RegisterUserCommand, Result<SuccessResponse<Guid>, ErrorResponse>>
{
    private readonly IRepository<AppUser, Guid> _users;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICacheService _cache;

    public RegisterUserCommandHandler(
        IRepository<AppUser, Guid> users,
        IUnitOfWork unitOfWork,
        ICacheService cache)
    {
        _users = users;
        _unitOfWork = unitOfWork;
        _cache = cache;
    }

    public async Task<Result<SuccessResponse<Guid>, ErrorResponse>> Handle(
        RegisterUserCommand request, CancellationToken cancellationToken)
    {
        var emailTaken = await _users.AnyAsync(u => u.Email == request.Email, cancellationToken);
        if (emailTaken)
            return Result<SuccessResponse<Guid>, ErrorResponse>
                .Failure(ErrorResponse.BadRequest("A user with this email already exists."));

        var user = new AppUser { Id = Guid.NewGuid(), Email = request.Email };

        await _users.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Invalidate the cached user list so the next read reflects the new user.
        await _cache.RemoveAsync(CacheKeys.UsersAll, cancellationToken);

        return Result<SuccessResponse<Guid>, ErrorResponse>
            .Succeed(SuccessResponse<Guid>.Created(user.Id));
    }
}
