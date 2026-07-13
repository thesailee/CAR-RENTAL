using LuxuryCarRental.Data;
using LuxuryCarRental.Models;
using Microsoft.EntityFrameworkCore;

namespace LuxuryCarRental.Repositories
{
    public class ReviewRepository : Repository<Review>, IReviewRepository
    {
        public ReviewRepository(LuxuryCarDbContext context) : base(context) { }

        public async Task<List<Review>> GetByVehicleAsync(int vehicleId) =>
            await _dbSet.Where(r => r.VehicleId == vehicleId).OrderByDescending(r => r.Date).ToListAsync();
    }
}
