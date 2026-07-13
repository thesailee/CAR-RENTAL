using LuxuryCarRental.Models;
using LuxuryCarRental.Repositories;

namespace LuxuryCarRental.Services
{
    public class VehicleService : IVehicleService
    {
        private readonly IVehicleRepository _vehicles;
        private readonly IMaintenanceLogRepository _logs;

        public VehicleService(IVehicleRepository vehicles, IMaintenanceLogRepository logs)
        {
            _vehicles = vehicles;
            _logs = logs;
        }

        public Task<List<Vehicle>> GetAllAsync() => _vehicles.GetAllAsync();

        public Task<List<Vehicle>> SearchAsync(string? category, decimal? maxPrice, bool? availableOnly) =>
            _vehicles.SearchAsync(category, maxPrice, availableOnly);

        public Task<Vehicle?> GetByIdAsync(int id) => _vehicles.GetByIdAsync(id);

        public Task<Vehicle?> GetWithDetailsAsync(int id) => _vehicles.GetWithDetailsAsync(id);

        public async Task CreateAsync(Vehicle vehicle)
        {
            await _vehicles.AddAsync(vehicle);
            await _vehicles.SaveChangesAsync();
        }

        public async Task UpdateAsync(Vehicle vehicle)
        {
            _vehicles.Update(vehicle);
            await _vehicles.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var vehicle = await _vehicles.GetByIdAsync(id);
            if (vehicle == null) return;
            _vehicles.Remove(vehicle);
            await _vehicles.SaveChangesAsync();
        }

        public async Task AddMaintenanceLogAsync(MaintenanceLog log)
        {
            await _logs.AddAsync(log);
            await _logs.SaveChangesAsync();

            // Reflect maintenance status back onto the vehicle, mirroring the React AdminPortal behaviour
            var vehicle = await _vehicles.GetByIdAsync(log.VehicleId);
            if (vehicle != null)
            {
                vehicle.Status = VehicleStatus.Maintenance;
                vehicle.Available = false;
                await _vehicles.SaveChangesAsync();
            }
        }
    }
}
