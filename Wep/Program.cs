using Microsoft.AspNetCore.Components.Authorization;
using MudBlazor.Services;
using Blazored.LocalStorage;
using Wep;
using Wep.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// HTTP Client para API externa
builder.Services.AddHttpClient("ApiClient", client =>
{
    var config = builder.Configuration;
    var baseUrl = config["ApiSettings:BaseUrl"];
    var apiPath = config["ApiSettings:ApiPath"];
    
    var normalizedBase = baseUrl!.TrimEnd('/') + "/";
    var normalizedPath = apiPath!.Trim('/') + "/";
    
    client.BaseAddress = new Uri(normalizedBase + normalizedPath);
    
    client.Timeout = TimeSpan.FromSeconds(30);
})
.ConfigurePrimaryHttpMessageHandler(() =>
{
    var handler = new HttpClientHandler();
    
    if (builder.Environment.IsDevelopment())
    {
        handler.ServerCertificateCustomValidationCallback = 
            HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
    }
    
    return handler;
});

// LocalStorage
builder.Services.AddBlazoredLocalStorage();

// Authorization (sin Authentication)
builder.Services.AddAuthorizationCore(options =>
{
    // No forzar autenticación en todos los endpoints
    options.FallbackPolicy = null;
});

builder.Services.AddCascadingAuthenticationState();

// Authentication State Provider
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthStateProvider>();

// Servicios
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();
builder.Services.AddScoped<IUserService, UserService>();

// MudBlazor
builder.Services.AddMudServices();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

// SIN Authentication ni Authorization middleware

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();