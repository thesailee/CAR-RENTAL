using LuxuryCarRental.Data;
using LuxuryCarRental.Models;
using Microsoft.EntityFrameworkCore;

namespace LuxuryCarRental.Repositories
{
    public class BookingRepository : Repository<Booking>, IBookingRepository
    {
        public BookingRepository(LuxuryCarDbContext context) : base(context) { }

        public async Task<List<Booking>> GetByVehicleAsync(int vehicleId) =>
            await _dbSet.Where(b => b.VehicleId == vehicleId).ToListAsync();

        public async Task<List<Booking>> GetByUserAsync(int userAccountId) =>
            await _dbSet.Include(b => b.Vehicle)
                .Where(b => b.UserAccountId == userAccountId)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();

        public async Task<List<Booking>> GetAllWithDetailsAsync() =>
            await _dbSet.Include(b => b.Vehicle)
                .Include(b => b.PromoCode)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();

        public async Task<bool> HasOverlapAsync(int vehicleId, DateTime pickUp, DateTime dropOff, int? excludeBookingId = null)
        {
            var query = _dbSet.Where(b =>
                b.VehicleId == vehicleId &&
                b.Status != BookingStatus.Cancelled &&
                pickUp <= b.DropOffDate && dropOff >= b.PickUpDate);

            if (excludeBookingId.HasValue)
                query = query.Where(b => b.Id != excludeBookingId.Value);

            return await query.AnyAsync();
        }
    }
}
