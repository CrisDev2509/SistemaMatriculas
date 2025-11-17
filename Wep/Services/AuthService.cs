using System.Net.Http.Json;
using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;
using Wep.Models.Auth;

namespace Wep.Services;

public class AuthService : IAuthService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILocalStorageService _localStorage;
    private readonly AuthenticationStateProvider _authStateProvider;

    public AuthService(
        IHttpClientFactory httpClientFactory,
        ILocalStorageService localStorage,
        AuthenticationStateProvider authStateProvider)
    {
        _httpClientFactory = httpClientFactory;
        _localStorage = localStorage;
        _authStateProvider = authStateProvider;
    }

    public async Task<LoginResponse?> LoginAsync(LoginModel model)
    {
        try
        {
            var httpClient = _httpClientFactory.CreateClient("ApiClient");
            
            var loginRequest = new LoginRequest
            {
                Username = model.Username,
                Password = model.Password
            };
            
            Console.WriteLine($"Attempting login to: {httpClient.BaseAddress}Auth/login");
            
            var response = await httpClient.PostAsJsonAsync("Auth/login", loginRequest);
            
            Console.WriteLine($"Response Status: {response.StatusCode}");
            
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Login failed: {errorContent}");
                return null;
            }

            var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
            if (result == null)
            {
                Console.WriteLine("Login result is null");
                return null;
            }

            // Guardar en LocalStorage
            await _localStorage.SetItemAsync("authToken", result.Token);
            await _localStorage.SetItemAsync("userId", result.UserId);
            await _localStorage.SetItemAsync("userRole", result.Role);

            // Notificar cambio de estado
            ((CustomAuthStateProvider)_authStateProvider).NotifyUserAuthentication(result.Token);

            Console.WriteLine("Login successful");
            return result;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Login error: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
            return null;
        }
    }

    public async Task LogoutAsync()
    {
        await _localStorage.RemoveItemAsync("authToken");
        await _localStorage.RemoveItemAsync("userId");
        await _localStorage.RemoveItemAsync("userRole");

        ((CustomAuthStateProvider)_authStateProvider).NotifyUserLogout();
    }

    public async Task<AuthState?> GetAuthStateAsync()
    {
        var token = await _localStorage.GetItemAsync<string>("authToken");
        
        if (string.IsNullOrEmpty(token))
            return null;

        return new AuthState
        {
            Token = token,
            UserId = await _localStorage.GetItemAsync<string>("userId") ?? "",
            Role = await _localStorage.GetItemAsync<string>("userRole") ?? ""
        };
    }
}