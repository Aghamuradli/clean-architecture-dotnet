using CleanArchitecture.Application.Common.Results;
using MediatR;

namespace CleanArchitecture.Application.Features.Users.Commands.RegisterUser;

public sealed record RegisterUserCommand(string Email)
    : IRequest<Result<SuccessResponse<Guid>, ErrorResponse>>;
