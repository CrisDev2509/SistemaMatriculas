namespace Wep.Models.User;

public class UserDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
    public string Dni { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string Gender { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    
    public string FullName => $"{Name} {Surname}";
}

public class UserDetailDto : UserDto
{
    public Guid? RepresentativeId { get; set; }
    public List<UserDto>? Children { get; set; }
    public AccountDto? Account { get; set; }
}

public class AccountDto
{
    public Guid Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public DateTime? LastLogin { get; set; }
}