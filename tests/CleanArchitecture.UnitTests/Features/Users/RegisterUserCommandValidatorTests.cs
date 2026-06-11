using CleanArchitecture.Application.Features.Users.Commands.RegisterUser;
using Xunit;

namespace CleanArchitecture.UnitTests.Features.Users;

public class RegisterUserCommandValidatorTests
{
    private readonly RegisterUserCommandValidator _validator = new();

    [Theory]
    [InlineData("")]
    [InlineData("notanemail")]
    [InlineData("trailing@")]
    public void Validate_WithInvalidEmail_Fails(string email)
    {
        var result = _validator.Validate(new RegisterUserCommand(email));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void Validate_WithValidEmail_Passes()
    {
        var result = _validator.Validate(new RegisterUserCommand("valid@example.com"));
        Assert.True(result.IsValid);
    }
}
