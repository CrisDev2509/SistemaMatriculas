using System.Net.Http.Headers;
using Blazored.LocalStorage;
using Wep.Models.User;

namespace Wep.Services;

public class UserService : IUserService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILocalStorageService _localStorage;

    public UserService(
        IHttpClientFactory httpClientFactory,
        ILocalStorageService localStorage)
    {
        _httpClientFactory = httpClientFactory;
        _localStorage = localStorage;
    }

    private async Task<HttpClient> GetAuthenticatedClientAsync()
    {
        var httpClient = _httpClientFactory.CreateClient("ApiClient");
        var token = await _localStorage.GetItemAsync<string>("authToken");
        
        if (!string.IsNullOrEmpty(token))
        {
            httpClient.DefaultRequestHeaders.Authorization = 
                new AuthenticationHeaderValue("Bearer", token);
        }
        
        return httpClient;
    }

    public async Task<List<UserDto>> GetAllAsync(string? role = null)
    {
        try
        {
            var httpClient = await GetAuthenticatedClientAsync();
            var url = "Users";
            if (!string.IsNullOrEmpty(role))
            {
                url += $"?role={role}";
            }
            
            var response = await httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<UserDto>>() ?? new();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error getting users: {ex.Message}");
            return new List<UserDto>();
        }
    }

    public async Task<UserDetailDto?> GetByIdAsync(Guid id)
    {
        try
        {
            var httpClient = await GetAuthenticatedClientAsync();
            var response = await httpClient.GetAsync($"Users/{id}");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<UserDetailDto>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error getting user: {ex.Message}");
            return null;
        }
    }

    public async Task<List<UserDto>> GetStudentsAsync()
    {
        try
        {
            var httpClient = await GetAuthenticatedClientAsync();
            var response = await httpClient.GetAsync("Students");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<UserDto>>() ?? new();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error getting students: {ex.Message}");
            return new List<UserDto>();
        }
    }
}