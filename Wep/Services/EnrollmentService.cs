using System.Net.Http.Headers;
using Blazored.LocalStorage;
using Wep.Models.Enrollment;

namespace Wep.Services;

public class EnrollmentService : IEnrollmentService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILocalStorageService _localStorage;

    public EnrollmentService(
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

    public async Task<List<EnrollmentDto>> GetAllAsync()
    {
        try
        {
            var httpClient = await GetAuthenticatedClientAsync();
            var response = await httpClient.GetAsync("Administrators/enrollments");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<EnrollmentDto>>() ?? new();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error getting enrollments: {ex.Message}");
            return new List<EnrollmentDto>();
        }
    }

    public async Task<EnrollmentDetailDto?> GetByIdAsync(Guid id)
    {
        try
        {
            var httpClient = await GetAuthenticatedClientAsync();
            var response = await httpClient.GetAsync($"Enrollments/{id}");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<EnrollmentDetailDto>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error getting enrollment: {ex.Message}");
            return null;
        }
    }

    public async Task<List<EnrollmentDto>> GetPendingAsync()
    {
        try
        {
            var httpClient = await GetAuthenticatedClientAsync();
            var response = await httpClient.GetAsync("Enrollments/pending");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<EnrollmentDto>>() ?? new();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error getting pending enrollments: {ex.Message}");
            return new List<EnrollmentDto>();
        }
    }

    public async Task<List<EnrollmentDto>> GetByRepresentativeAsync(Guid representativeId)
    {
        try
        {
            var httpClient = await GetAuthenticatedClientAsync();
            var response = await httpClient.GetAsync($"Representatives/{representativeId}/enrollments");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<EnrollmentDto>>() ?? new();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error getting representative enrollments: {ex.Message}");
            return new List<EnrollmentDto>();
        }
    }

    public async Task<EnrollmentDto?> CreateAsync(CreateEnrollmentModel model)
    {
        try
        {
            var httpClient = await GetAuthenticatedClientAsync();
            var response = await httpClient.PostAsJsonAsync("Enrollments", model);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<EnrollmentDto>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error creating enrollment: {ex.Message}");
            return null;
        }
    }

    public async Task<bool> SubmitForReviewAsync(Guid id)
    {
        try
        {
            var httpClient = await GetAuthenticatedClientAsync();
            var response = await httpClient.PostAsync($"Enrollments/{id}/submit", null);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error submitting enrollment: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> ApproveAsync(Guid id)
    {
        try
        {
            var httpClient = await GetAuthenticatedClientAsync();
            var response = await httpClient.PostAsync($"Enrollments/{id}/approve", null);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error approving enrollment: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> RejectAsync(Guid id, string reason)
    {
        try
        {
            var httpClient = await GetAuthenticatedClientAsync();
            var content = JsonContent.Create(new { enrollmentId = id, reason });
            var response = await httpClient.PostAsync($"/Enrollments/{id}/reject", content);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error rejecting enrollment: {ex.Message}");
            return false;
        }
    }

    public async Task<EnrollmentStatisticsDto?> GetStatisticsAsync()
    {
        try
        {
            var httpClient = await GetAuthenticatedClientAsync();
            var response = await httpClient.GetAsync("Administrators/statistics");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<EnrollmentStatisticsDto>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error getting statistics: {ex.Message}");
            return null;
        }
    }
}