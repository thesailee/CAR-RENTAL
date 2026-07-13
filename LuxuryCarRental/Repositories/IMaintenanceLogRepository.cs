using LuxuryCarRental.Models;

namespace LuxuryCarRental.Repositories
{
    public interface IMaintenanceLogRepository : IRepository<MaintenanceLog>
    {
        Task<List<MaintenanceLog>> GetByVehicleAsync(int vehicleId);
    }
}
