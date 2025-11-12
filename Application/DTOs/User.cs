namespace Application.DTOs;

public record UserDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = null!;
    public string Surname { get; init; } = null!;
    public string Dni { get; init; } = null!;
    public string Email { get; init; } = null!;
    public string? Phone { get; init; }
    public string Gender { get; init; } = null!;
    public string Role { get; init; } = null!;
}

public record UserDetailDto : UserDto
{
    public Guid? RepresentativeId { get; init; }
    public List<UserDto>? Children { get; init; }
    public AccountDto? Account { get; init; }
}

public record AccountDto
{
    public Guid Id { get; init; }
    public string Username { get; init; } = null!;
    public DateTime? LastLogin { get; init; }
}