using Wep.Models.Auth;

namespace Wep.Services;

public interface IAuthService
{
    Task<LoginResponse?> LoginAsync(LoginModel model);
    Task LogoutAsync();
    Task<AuthState?> GetAuthStateAsync();
}