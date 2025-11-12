using MediatR;

namespace Application.Features.Users.Commands;

public record LoginCommand : IRequest<LoginResponse>
{
    public string Username { get; init; } = null!;
    public string Password { get; init; } = null!;
}

public record LoginResponse(string Token, Guid UserId, string Role);