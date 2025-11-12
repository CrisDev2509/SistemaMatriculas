using MediatR;

namespace Application.Features.Users.Commands;

public class UpdateUserCommand : IRequest<Unit>
{
    public Guid Id { get; init; }
    public string Name { get; init; } = null!;
    public string Surname { get; init; } = null!;
    public string Email { get; init; } = null!;
    public string? Phone { get; init; }
}