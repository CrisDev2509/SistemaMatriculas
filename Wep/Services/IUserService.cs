using Wep.Models.User;

namespace Wep.Services;

public interface IUserService
{
    Task<List<UserDto>> GetAllAsync(string? role = null);
    Task<UserDetailDto?> GetByIdAsync(Guid id);
    Task<List<UserDto>> GetStudentsAsync();
}