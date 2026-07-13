using LuxuryCarRental.Models;

namespace LuxuryCarRental.Services
{
    public interface IAccountService
    {
        Task<UserAccount?> GetByIdAsync(int id);
        Task<UserAccount?> GetWithWishlistAsync(int id);
        Task ToggleWishlistAsync(int userAccountId, int vehicleId);
        Task<List<Vehicle>> GetWishlistVehiclesAsync(int userAccountId);
    }
}
