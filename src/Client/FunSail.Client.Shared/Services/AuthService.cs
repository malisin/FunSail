using System;
using System.Threading.Tasks;

namespace FunSail.Client.Shared.Services
{
    public class AuthService : IAuthService
    {
        private string? _cachedToken;
        private string _currentUserEmail = string.Empty;

        public bool IsAuthenticated => !string.IsNullOrEmpty(_cachedToken);
        public string CurrentUserEmail => _currentUserEmail;

        public async Task<bool> LoginAsync(string email, string password)
        {
            // Simulate API round-trip delay
            await Task.Delay(800);

            if (email.Contains("@") && password.Length >= 6)
            {
                _cachedToken = "mock_jwt_token_" + Guid.NewGuid().ToString("N");
                _currentUserEmail = email;
                return true;
            }
            return false;
        }

        public async Task<bool> RegisterAsync(string email, string password, string firstName, string lastName)
        {
            await Task.Delay(800);
            if (email.Contains("@") && password.Length >= 6)
            {
                _cachedToken = "mock_jwt_token_" + Guid.NewGuid().ToString("N");
                _currentUserEmail = email;
                return true;
            }
            return false;
        }

        public Task LogoutAsync()
        {
            _cachedToken = null;
            _currentUserEmail = string.Empty;
            return Task.CompletedTask;
        }

        public Task<string?> GetTokenAsync()
        {
            return Task.FromResult(_cachedToken);
        }
    }
}
