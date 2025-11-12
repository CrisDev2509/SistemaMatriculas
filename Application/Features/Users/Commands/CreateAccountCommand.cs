using MediatR;

namespace Application.Features.Users.Commands;

public record CreateAccountCommand : IRequest<Unit>
{
    public Guid UserId { get; init; }
    public string Username { get; init; } = null!;
    public string Password { get; init; } = null!;
}