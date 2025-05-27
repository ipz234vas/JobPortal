using BlazorClient;
using BlazorClient.Services;
using BlazorClient.Services.Auth;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");


builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();

builder.Services.AddScoped<AuthenticationStateProvider, JwtAuthenticationStateProvider>();
builder.Services.AddScoped<CustomAuthorizationHandler>();
builder.Services.AddScoped<IJobService, JobService>();
builder.Services.AddScoped<IJobApplicationService, JobApplicationService>();
builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddScoped(sp =>
{
    var handler = sp.GetRequiredService<CustomAuthorizationHandler>();
    handler.InnerHandler = new HttpClientHandler();

    var client = new HttpClient(handler)
    {
        BaseAddress = new Uri("https://localhost:7070/api/")
    };

    return client;
});


await builder.Build().RunAsync();
