using LuxuryCarRental.Models;

namespace LuxuryCarRental.Repositories
{
    public interface IVehicleRepository : IRepository<Vehicle>
    {
        Task<Vehicle?> GetWithDetailsAsync(int id); // includes MaintenanceLogs + Reviews
        Task<List<Vehicle>> SearchAsync(string? category, decimal? maxPrice, bool? availableOnly);
    }
}
