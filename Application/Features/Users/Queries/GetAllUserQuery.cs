using Application.DTOs;
using MediatR;

namespace Application.Features.Users.Queries;


public record GetAllUsersQuery : IRequest<List<UserDto>>
{
    public string? Role { get; init; }
}