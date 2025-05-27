using BlazorClient.Models;

namespace BlazorClient.Services.Auth
{
    public interface IAuthService
    {
        Task<string?> LoginAsync(LoginRequest loginRequest);
        Task<string?> RegisterAsync(RegisterRequest registerRequest);
    }
}
