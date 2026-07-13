using LuxuryCarRental.Data;
using LuxuryCarRental.Models;
using Microsoft.EntityFrameworkCore;

namespace LuxuryCarRental.Repositories
{
    public class UserAccountRepository : Repository<UserAccount>, IUserAccountRepository
    {
        public UserAccountRepository(LuxuryCarDbContext context) : base(context) { }

        public async Task<UserAccount?> GetByEmailAsync(string email) =>
            await _dbSet.FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());

        public async Task<UserAccount?> GetWithWishlistAsync(int id) =>
            await _dbSet.Include(u => u.Wishlist).ThenInclude(w => w.Vehicle)
                .FirstOrDefaultAsync(u => u.Id == id);
    }
}
