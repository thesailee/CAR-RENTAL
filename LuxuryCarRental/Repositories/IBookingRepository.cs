using LuxuryCarRental.Models;

namespace LuxuryCarRental.Repositories
{
    public interface IBookingRepository : IRepository<Booking>
    {
        Task<List<Booking>> GetByVehicleAsync(int vehicleId);
        Task<List<Booking>> GetByUserAsync(int userAccountId);
        Task<List<Booking>> GetAllWithDetailsAsync();
        Task<bool> HasOverlapAsync(int vehicleId, DateTime pickUp, DateTime dropOff, int? excludeBookingId = null);
    }
}
