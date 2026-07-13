using LuxuryCarRental.Models;

namespace LuxuryCarRental.Services
{
    public interface IVehicleService
    {
        Task<List<Vehicle>> GetAllAsync();
        Task<List<Vehicle>> SearchAsync(string? category, decimal? maxPrice, bool? availableOnly);
        Task<Vehicle?> GetByIdAsync(int id);
        Task<Vehicle?> GetWithDetailsAsync(int id);
        Task CreateAsync(Vehicle vehicle);
        Task UpdateAsync(Vehicle vehicle);
        Task DeleteAsync(int id);
        Task AddMaintenanceLogAsync(MaintenanceLog log);
    }
}
