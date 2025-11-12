using MediatR;

namespace Application.Features.Users.Commands;

public record ChangePasswordCommand : IRequest<Unit>
{
    public Guid UserId { get; init; }
    public string CurrentPassword { get; init; } = null!;
    public string NewPassword { get; init; } = null!;
}