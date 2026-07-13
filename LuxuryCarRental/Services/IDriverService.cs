using LuxuryCarRental.Models;

namespace LuxuryCarRental.Services
{
    public interface IDriverService
    {
        Task<List<DriverApplication>> GetAllAsync();
        Task SubmitApplicationAsync(DriverApplication application);
        Task UpdateStatusAsync(int id, string status);
    }
}
