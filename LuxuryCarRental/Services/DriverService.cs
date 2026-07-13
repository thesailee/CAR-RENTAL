using LuxuryCarRental.Models;
using LuxuryCarRental.Repositories;

namespace LuxuryCarRental.Services
{
    public class DriverService : IDriverService
    {
        private readonly IDriverApplicationRepository _applications;

        public DriverService(IDriverApplicationRepository applications)
        {
            _applications = applications;
        }

        public Task<List<DriverApplication>> GetAllAsync() => _applications.GetAllAsync();

        public async Task SubmitApplicationAsync(DriverApplication application)
        {
            application.Status = DriverApplicationStatus.Pending;
            application.AppliedAt = DateTime.UtcNow;
            await _applications.AddAsync(application);
            await _applications.SaveChangesAsync();
        }

        public async Task UpdateStatusAsync(int id, string status)
        {
            var application = await _applications.GetByIdAsync(id);
            if (application == null) return;
            application.Status = status;
            await _applications.SaveChangesAsync();
        }
    }
}
