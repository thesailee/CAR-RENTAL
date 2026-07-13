using LuxuryCarRental.Data;
using LuxuryCarRental.Models;

namespace LuxuryCarRental.Repositories
{
    public class DriverApplicationRepository : Repository<DriverApplication>, IDriverApplicationRepository
    {
        public DriverApplicationRepository(LuxuryCarDbContext context) : base(context) { }
    }
}
