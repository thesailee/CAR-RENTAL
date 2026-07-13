using LuxuryCarRental.Data;
using LuxuryCarRental.Models;
using LuxuryCarRental.Repositories;
using Microsoft.EntityFrameworkCore;

namespace LuxuryCarRental.Services
{
    public class AccountService : IAccountService
    {
        private readonly IUserAccountRepository _users;
        private readonly LuxuryCarDbContext _context;

        public AccountService(IUserAccountRepository users, LuxuryCarDbContext context)
        {
            _users = users;
            _context = context;
        }

        public Task<UserAccount?> GetByIdAsync(int id) => _users.GetByIdAsync(id);

        public Task<UserAccount?> GetWithWishlistAsync(int id) => _users.GetWithWishlistAsync(id);

        public async Task ToggleWishlistAsync(int userAccountId, int vehicleId)
        {
            var existing = await _context.WishlistItems
                .FirstOrDefaultAsync(w => w.UserAccountId == userAccountId && w.VehicleId == vehicleId);

            if (existing != null)
            {
                _context.WishlistItems.Remove(existing);
            }
            else
            {
                _context.WishlistItems.Add(new WishlistItem { UserAccountId = userAccountId, VehicleId = vehicleId });
            }

            await _context.SaveChangesAsync();
        }

        public async Task<List<Vehicle>> GetWishlistVehiclesAsync(int userAccountId) =>
            await _context.WishlistItems
                .Where(w => w.UserAccountId == userAccountId)
                .Select(w => w.Vehicle!)
                .ToListAsync();
    }
}
