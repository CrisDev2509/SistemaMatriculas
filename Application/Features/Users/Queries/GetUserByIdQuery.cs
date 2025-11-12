using Application.DTOs;
using MediatR;

namespace Application.Features.Users.Queries;

public record GetUserByIdQuery(Guid Id) : IRequest<UserDetailDto>;