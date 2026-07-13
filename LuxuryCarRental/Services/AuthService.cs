using LuxuryCarRental.Models;
using LuxuryCarRental.Repositories;

namespace LuxuryCarRental.Services
{
    // WARNING: this service intentionally stores and compares passwords in PLAIN TEXT.
    // This is only acceptable for a classroom / learning project, per the assignment spec.
    // Do NOT use this pattern in a production application - use ASP.NET Core Identity
    // or a proper password hashing library (e.g. BCrypt.Net) instead.
    public class AuthService : IAuthService
    {
        private readonly IUserAccountRepository _users;

        public AuthService(IUserAccountRepository users)
        {
            _users = users;
        }

        public async Task<UserAccount?> LoginAsync(string email, string password)
        {
            var user = await _users.GetByEmailAsync(email);
            if (user == null) return null;
            return user.Password == password ? user : null; // direct plain-text comparison
        }

        public async Task<(bool success, string? error, UserAccount? user)> RegisterAsync(string fullName, string email, string password, string? phone)
        {
            var existing = await _users.GetByEmailAsync(email);
            if (existing != null)
                return (false, "Email nay da duoc dang ky.", null);

            var user = new UserAccount
            {
                FullName = fullName,
                Email = email,
                Password = password, // stored as plain text on purpose
                Phone = phone,
                Role = UserRole.Customer,
                LicenseStatusValue = LicenseStatus.None,
                LoyaltyPoints = 0,
                IsVip = false,
                CreatedAt = DateTime.UtcNow
            };

            await _users.AddAsync(user);
            await _users.SaveChangesAsync();
            return (true, null, user);
        }
    }
}
