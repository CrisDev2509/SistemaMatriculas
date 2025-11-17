using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Components.Authorization;
using Blazored.LocalStorage;

namespace Wep.Services;

public class CustomAuthStateProvider : AuthenticationStateProvider
{
    private readonly ILocalStorageService _localStorage;

    public CustomAuthStateProvider(ILocalStorageService localStorage)
    {
        _localStorage = localStorage;
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        try
        {
            var token = await _localStorage.GetItemAsync<string>("authToken");

            Console.WriteLine($"CustomAuthStateProvider: Token = {(string.IsNullOrEmpty(token) ? "null" : "exists")}");

            if (string.IsNullOrEmpty(token))
            {
                return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
            }

            var claims = ParseClaimsFromJwt(token);
            
            // IMPORTANTE: Mapear el claim de rol al tipo estándar
            var mappedClaims = MapClaims(claims);
            
            var identity = new ClaimsIdentity(mappedClaims, "jwt");
            var user = new ClaimsPrincipal(identity);

            Console.WriteLine($"CustomAuthStateProvider: User authenticated as {user.Identity?.Name}");
            Console.WriteLine($"CustomAuthStateProvider: Role = {user.FindFirst(ClaimTypes.Role)?.Value}");

            return new AuthenticationState(user);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"CustomAuthStateProvider: Error = {ex.Message}");
            return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
        }
    }

    public void NotifyUserAuthentication(string token)
    {
        var claims = ParseClaimsFromJwt(token);
        var mappedClaims = MapClaims(claims);
        var identity = new ClaimsIdentity(mappedClaims, "jwt");
        var user = new ClaimsPrincipal(identity);

        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(user)));
    }

    public void NotifyUserLogout()
    {
        var identity = new ClaimsIdentity();
        var user = new ClaimsPrincipal(identity);

        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(user)));
    }

    private IEnumerable<Claim> ParseClaimsFromJwt(string jwt)
    {
        try
        {
            var handler = new JwtSecurityTokenHandler();
            var token = handler.ReadJwtToken(jwt);
            
            Console.WriteLine("Claims en el token:");
            foreach (var claim in token.Claims)
            {
                Console.WriteLine($"  {claim.Type}: {claim.Value}");
            }
            
            return token.Claims;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error parsing JWT: {ex.Message}");
            return Enumerable.Empty<Claim>();
        }
    }

    private IEnumerable<Claim> MapClaims(IEnumerable<Claim> claims)
    {
        var mappedClaims = new List<Claim>();

        foreach (var claim in claims)
        {
            
            if (claim.Type == "http://schemas.microsoft.com/ws/2008/06/identity/claims/role")
            {
                mappedClaims.Add(new Claim(ClaimTypes.Role, claim.Value));
                Console.WriteLine($"Mapped role claim: {claim.Value}");
            }
            
            else if (claim.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name")
            {
                mappedClaims.Add(new Claim(ClaimTypes.Name, claim.Value));
            }
            
            else if (claim.Type == "sub")
            {
                mappedClaims.Add(new Claim(ClaimTypes.NameIdentifier, claim.Value));
            }
            else
            {
                mappedClaims.Add(claim);
            }
        }

        return mappedClaims;
    }
}