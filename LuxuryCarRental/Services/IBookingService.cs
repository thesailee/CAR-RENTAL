using LuxuryCarRental.Models;
using LuxuryCarRental.ViewModels;

namespace LuxuryCarRental.Services
{
    public interface IBookingService
    {
        BookingPriceQuoteResult CalculateQuote(BookingPriceQuoteRequest request, Vehicle vehicle, PromoCode? promo);
        Task<PromoCode?> ValidatePromoAsync(string code, decimal subtotal);
        Task<Booking> CreateBookingAsync(BookingCreateViewModel model, Vehicle vehicle, int? userAccountId);
        Task<List<Booking>> GetAllAsync();
        Task<Booking?> GetByIdAsync(int id);
        Task<List<Booking>> GetByUserAsync(int userAccountId);
        Task UpdateStatusAsync(int bookingId, string status);
        Task UpdatePaymentStatusAsync(int bookingId, string paymentStatus);
    }
}
