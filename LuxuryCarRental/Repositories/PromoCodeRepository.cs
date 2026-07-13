using LuxuryCarRental.Data;
using LuxuryCarRental.Models;
using Microsoft.EntityFrameworkCore;

namespace LuxuryCarRental.Repositories
{
    public class PromoCodeRepository : Repository<PromoCode>, IPromoCodeRepository
    {
        public PromoCodeRepository(LuxuryCarDbContext context) : base(context) { }

        public async Task<PromoCode?> GetByCodeAsync(string code) =>
            await _dbSet.FirstOrDefaultAsync(p => p.Code.ToUpper() == code.ToUpper());
    }
}
