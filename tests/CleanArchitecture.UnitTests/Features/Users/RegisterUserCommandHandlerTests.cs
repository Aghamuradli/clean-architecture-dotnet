using System.Linq.Expressions;
using CleanArchitecture.Application.Abstractions.Caching;
using CleanArchitecture.Application.Abstractions.Persistence;
using CleanArchitecture.Application.Abstractions.Repositories;
using CleanArchitecture.Application.Common.Caching;
using CleanArchitecture.Application.Features.Users.Commands.RegisterUser;
using CleanArchitecture.Domain.Users;
using NSubstitute;
using Xunit;

namespace CleanArchitecture.UnitTests.Features.Users;

public class RegisterUserCommandHandlerTests
{
    private readonly IRepository<AppUser, Guid> _users = Substitute.For<IRepository<AppUser, Guid>>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly ICacheService _cache = Substitute.For<ICacheService>();
    private readonly RegisterUserCommandHandler _sut;

    public RegisterUserCommandHandlerTests()
    {
        _sut = new RegisterUserCommandHandler(_users, _unitOfWork, _cache);
    }

    [Fact]
    public async Task Handle_WhenEmailIsNew_CreatesUserAndReturnsCreated()
    {
        _users.AnyAsync(Arg.Any<Expression<Func<AppUser, bool>>>(), Arg.Any<CancellationToken>())
            .Returns(false);

        var result = await _sut.Handle(new RegisterUserCommand("new@example.com"), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(201, result.Success!.StatusCode);
        await _users.Received(1).AddAsync(
            Arg.Is<AppUser>(u => u.Email == "new@example.com"), Arg.Any<CancellationToken>());
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WhenEmailAlreadyExists_ReturnsBadRequest()
    {
        _users.AnyAsync(Arg.Any<Expression<Func<AppUser, bool>>>(), Arg.Any<CancellationToken>())
            .Returns(true);

        var result = await _sut.Handle(new RegisterUserCommand("taken@example.com"), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(400, result.Error!.StatusCode);
        await _users.DidNotReceive().AddAsync(Arg.Any<AppUser>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WhenUserCreated_InvalidatesUsersCache()
    {
        _users.AnyAsync(Arg.Any<Expression<Func<AppUser, bool>>>(), Arg.Any<CancellationToken>())
            .Returns(false);

        await _sut.Handle(new RegisterUserCommand("a@b.com"), CancellationToken.None);

        await _cache.Received(1).RemoveAsync(CacheKeys.UsersAll, Arg.Any<CancellationToken>());
    }
}
