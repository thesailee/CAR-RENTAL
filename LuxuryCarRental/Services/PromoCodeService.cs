using LuxuryCarRental.Models;
using LuxuryCarRental.Repositories;

namespace LuxuryCarRental.Services
{
    public class PromoCodeService : IPromoCodeService
    {
        private readonly IPromoCodeRepository _promoCodes;

        public PromoCodeService(IPromoCodeRepository promoCodes)
        {
            _promoCodes = promoCodes;
        }

        public Task<List<PromoCode>> GetAllAsync() => _promoCodes.GetAllAsync();

        public Task<PromoCode?> GetByIdAsync(int id) => _promoCodes.GetByIdAsync(id);

        public async Task CreateAsync(PromoCode promo)
        {
            await _promoCodes.AddAsync(promo);
            await _promoCodes.SaveChangesAsync();
        }

        public async Task UpdateAsync(PromoCode promo)
        {
            _promoCodes.Update(promo);
            await _promoCodes.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var promo = await _promoCodes.GetByIdAsync(id);
            if (promo == null) return;
            _promoCodes.Remove(promo);
            await _promoCodes.SaveChangesAsync();
        }
    }
}
