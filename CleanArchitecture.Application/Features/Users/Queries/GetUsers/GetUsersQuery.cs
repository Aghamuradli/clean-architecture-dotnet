using CleanArchitecture.Application.Common.Results;
using CleanArchitecture.Application.Features.Users.Dtos;
using MediatR;

namespace CleanArchitecture.Application.Features.Users.Queries.GetUsers;

public sealed record GetUsersQuery
    : IRequest<Result<SuccessResponse<List<UserDto>>, ErrorResponse>>;
