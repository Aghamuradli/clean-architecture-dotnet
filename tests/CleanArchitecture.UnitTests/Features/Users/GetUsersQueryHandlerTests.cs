using CleanArchitecture.Application.Abstractions.Caching;
using CleanArchitecture.Application.Abstractions.Repositories;
using CleanArchitecture.Application.Features.Users.Dtos;
using CleanArchitecture.Application.Features.Users.Queries.GetUsers;
using CleanArchitecture.Domain.Users;
using NSubstitute;
using Xunit;

namespace CleanArchitecture.UnitTests.Features.Users;

public class GetUsersQueryHandlerTests
{
    private readonly IRepository<AppUser, Guid> _users = Substitute.For<IRepository<AppUser, Guid>>();
    private readonly ICacheService _cache = Substitute.For<ICacheService>();
    private readonly GetUsersQueryHandler _sut;

    public GetUsersQueryHandlerTests()
    {
        // Make the cache transparent: always execute the factory so we test the real logic.
        _cache.GetOrCreateAsync(
                Arg.Any<string>(),
                Arg.Any<Func<CancellationToken, Task<List<UserDto>>>>(),
                Arg.Any<TimeSpan?>(),
                Arg.Any<CancellationToken>())
            .Returns(call => call.Arg<Func<CancellationToken, Task<List<UserDto>>>>()(call.Arg<CancellationToken>()));

        _sut = new GetUsersQueryHandler(_users, _cache);
    }

    [Fact]
    public async Task Handle_MapsUsersToDtos()
    {
        var users = new List<AppUser>
        {
            new() { Id = Guid.NewGuid(), Email = "a@example.com" },
            new() { Id = Guid.NewGuid(), Email = "b@example.com" }
        };
        _users.GetAllListAsync(Arg.Any<CancellationToken>()).Returns(users);

        var result = await _sut.Handle(new GetUsersQuery(), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.Success!.Data.Count);
        Assert.Contains(result.Success.Data, u => u.Email == "a@example.com");
    }

    [Fact]
    public async Task Handle_WhenNoUsers_ReturnsEmptyList()
    {
        _users.GetAllListAsync(Arg.Any<CancellationToken>()).Returns(new List<AppUser>());

        var result = await _sut.Handle(new GetUsersQuery(), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Empty(result.Success!.Data);
    }
}
