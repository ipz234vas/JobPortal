using BlazorClient.Models;
using System.Net.Http.Json;

namespace BlazorClient.Services.Auth
{
    public class AuthService : IAuthService
    {
        private class LoginResponse
        {
            public string Token { get; set; }
        }

        private readonly HttpClient _httpClient;

        public AuthService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string?> LoginAsync(LoginRequest loginRequest)
        {
            var response = await _httpClient.PostAsJsonAsync("account/login", loginRequest);

            if (response.IsSuccessStatusCode)
            {
                var loginResponse = await response.Content.ReadFromJsonAsync<LoginResponse>();
                return loginResponse?.Token;
            }

            return null;
        }

        public async Task<string?> RegisterAsync(RegisterRequest registerRequest)
        {
            var response = await _httpClient.PostAsJsonAsync("account/register", registerRequest);

            if (response.IsSuccessStatusCode)
            {
                return "Registration successful.";
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return $"Registration failed: {errorContent}";
        }

    }
}
