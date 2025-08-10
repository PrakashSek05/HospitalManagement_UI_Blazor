using HospitalManagement.UI.Components;
using Microsoft.AspNetCore.Components.Authorization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Net.Http.Headers;
using HospitalManagement.UI.Auth;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// API base
builder.Services.AddSingleton(new Uri("https://localhost:5182")); // <-- your API base

// HttpClient for API calls
builder.Services.AddScoped(sp =>
{
    var baseAddress = sp.GetRequiredService<Uri>();
    var http = new HttpClient { BaseAddress = baseAddress };
    return http;
});

// Token holder + auth header handler (optional if you already added)
builder.Services.AddScoped<TokenProvider>();
builder.Services.AddTransient<AuthHeaderHandler>();

// HttpClient with bearer auto-injected (for your Refit/typed clients if any)
builder.Services.AddHttpClient("ApiWithAuth", (sp, c) =>
{
    c.BaseAddress = sp.GetRequiredService<Uri>();
}).AddHttpMessageHandler<AuthHeaderHandler>();

// Blazor auth
builder.Services.AddAuthorizationCore();
builder.Services.AddScoped<AuthenticationStateProvider, JwtAuthStateProvider>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
