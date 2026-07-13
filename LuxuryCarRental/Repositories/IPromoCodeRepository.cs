using LuxuryCarRental.Models;

namespace LuxuryCarRental.Repositories
{
    public interface IPromoCodeRepository : IRepository<PromoCode>
    {
        Task<PromoCode?> GetByCodeAsync(string code);
    }
}
