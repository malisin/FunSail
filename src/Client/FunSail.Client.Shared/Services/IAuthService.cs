using System.Threading.Tasks;

namespace FunSail.Client.Shared.Services
{
    public interface IAuthService
    {
        bool IsAuthenticated { get; }
        string CurrentUserEmail { get; }
        Task<bool> LoginAsync(string email, string password);
        Task<bool> RegisterAsync(string email, string password, string firstName, string lastName);
        Task LogoutAsync();
        Task<string?> GetTokenAsync();
    }
}
