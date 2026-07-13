using LuxuryCarRental.Data;
using LuxuryCarRental.Models;
using Microsoft.EntityFrameworkCore;

namespace LuxuryCarRental.Repositories
{
    public class VehicleRepository : Repository<Vehicle>, IVehicleRepository
    {
        public VehicleRepository(LuxuryCarDbContext context) : base(context) { }

        public async Task<Vehicle?> GetWithDetailsAsync(int id) =>
            await _dbSet
                .Include(v => v.MaintenanceLogs)
                .Include(v => v.Reviews)
                .FirstOrDefaultAsync(v => v.Id == id);

        public async Task<List<Vehicle>> SearchAsync(string? category, decimal? maxPrice, bool? availableOnly)
        {
            var query = _dbSet.AsQueryable();

            if (!string.IsNullOrWhiteSpace(category))
                query = query.Where(v => v.Category == category);

            if (maxPrice.HasValue)
                query = query.Where(v => v.PricePerDay <= maxPrice.Value);

            if (availableOnly == true)
                query = query.Where(v => v.Available && v.Status == VehicleStatus.Available);

            return await query.OrderBy(v => v.Brand).ThenBy(v => v.Model).ToListAsync();
        }
    }
}
