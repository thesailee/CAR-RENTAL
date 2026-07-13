using LuxuryCarRental.Models;

namespace LuxuryCarRental.Services
{
    public interface IPromoCodeService
    {
        Task<List<PromoCode>> GetAllAsync();
        Task<PromoCode?> GetByIdAsync(int id);
        Task CreateAsync(PromoCode promo);
        Task UpdateAsync(PromoCode promo);
        Task DeleteAsync(int id);
    }
}
