using LuxuryCarRental.Models;
using LuxuryCarRental.Repositories;

namespace LuxuryCarRental.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IReviewRepository _reviews;

        public ReviewService(IReviewRepository reviews)
        {
            _reviews = reviews;
        }

        public Task<List<Review>> GetByVehicleAsync(int vehicleId) => _reviews.GetByVehicleAsync(vehicleId);

        public async Task AddAsync(Review review)
        {
            await _reviews.AddAsync(review);
            await _reviews.SaveChangesAsync();
        }

        public async Task ReplyAsync(int reviewId, string reply)
        {
            var review = await _reviews.GetByIdAsync(reviewId);
            if (review == null) return;
            review.OwnerReply = reply;
            await _reviews.SaveChangesAsync();
        }
    }
}
