using LuxuryCarRental.Data;
using LuxuryCarRental.Models;
using Microsoft.EntityFrameworkCore;

namespace LuxuryCarRental.Repositories
{
    public class MaintenanceLogRepository : Repository<MaintenanceLog>, IMaintenanceLogRepository
    {
        public MaintenanceLogRepository(LuxuryCarDbContext context) : base(context) { }

        public async Task<List<MaintenanceLog>> GetByVehicleAsync(int vehicleId) =>
            await _dbSet.Where(m => m.VehicleId == vehicleId).OrderByDescending(m => m.Date).ToListAsync();
    }
}
