using LuxuryCarRental.Models;

namespace LuxuryCarRental.Repositories
{
    public interface IUserAccountRepository : IRepository<UserAccount>
    {
        Task<UserAccount?> GetByEmailAsync(string email);
        Task<UserAccount?> GetWithWishlistAsync(int id);
    }
}
