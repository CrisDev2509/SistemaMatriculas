using Application.DTOs;
using MediatR;

namespace Application.Features.Users.Commands;

public record CreateUserCommand : IRequest<UserDto>
{
    public string Name { get; init; } = null!;
    public string Surname { get; init; } = null!;
    public string Dni { get; init; } = null!;
    public string Email { get; init; } = null!;
    public string? Phone { get; init; }
    public string Gender { get; init; } = null!;
    public string Role { get; init; } = null!;
    public Guid? RepresentativeId { get; init; }
}