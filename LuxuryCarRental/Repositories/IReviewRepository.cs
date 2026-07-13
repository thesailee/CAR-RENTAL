using LuxuryCarRental.Models;

namespace LuxuryCarRental.Repositories
{
    public interface IReviewRepository : IRepository<Review>
    {
        Task<List<Review>> GetByVehicleAsync(int vehicleId);
    }
}
