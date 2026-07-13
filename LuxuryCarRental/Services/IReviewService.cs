using LuxuryCarRental.Models;

namespace LuxuryCarRental.Services
{
    public interface IReviewService
    {
        Task<List<Review>> GetByVehicleAsync(int vehicleId);
        Task AddAsync(Review review);
        Task ReplyAsync(int reviewId, string reply);
    }
}
