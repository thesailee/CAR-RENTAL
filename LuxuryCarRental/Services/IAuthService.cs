using LuxuryCarRental.Models;

namespace LuxuryCarRental.Services
{
    public interface IAuthService
    {
        // Plain-text comparison login, per the (intentionally insecure) student-project requirement.
        Task<UserAccount?> LoginAsync(string email, string password);
        Task<(bool success, string? error, UserAccount? user)> RegisterAsync(string fullName, string email, string password, string? phone);
    }
}
