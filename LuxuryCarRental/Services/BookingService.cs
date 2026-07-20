using LuxuryCarRental.Models;
using LuxuryCarRental.Repositories;
using LuxuryCarRental.ViewModels;

namespace LuxuryCarRental.Services
{
    // Pricing rules ported 1:1 from the original BookingForm.tsx logic:
    //  - insurance: basic = $0/day, premium = $25/day, zero-deductible = $50/day
    //  - chauffeur: $80/day flat if requested
    //  - subtotal = (pricePerDay + insurance/day + chauffeur/day) * days
    //  - promo discount: percentage -> round(subtotal * value/100), fixed -> value
    //  - using loyalty points subtracts an additional flat $50
    //  - loyalty points earned = floor(total * 0.1)
    public class BookingService : IBookingService
    {
        private const decimal InsurancePremiumPerDay = 25m;
        private const decimal InsuranceZeroPerDay = 50m;
        private const decimal ChauffeurPerDay = 80m;
        private const decimal LoyaltyPointsFlatDiscount = 50m;

        private readonly IBookingRepository _bookings;
        private readonly IPromoCodeRepository _promoCodes;
        private readonly IVehicleRepository _vehicles;

        public BookingService(IBookingRepository bookings, IPromoCodeRepository promoCodes, IVehicleRepository vehicles)
        {
            _bookings = bookings;
            _promoCodes = promoCodes;
            _vehicles = vehicles;
        }

        private static decimal GetInsurancePricePerDay(string insuranceType) => insuranceType switch
        {
            InsuranceOption.Premium => InsurancePremiumPerDay,
            InsuranceOption.Zero => InsuranceZeroPerDay,
            _ => 0m
        };

        private static int CalculateDays(DateTime pickUp, DateTime dropOff)
        {
            var days = (dropOff.Date - pickUp.Date).Days;
            return days < 1 ? 1 : days;
        }

        public BookingPriceQuoteResult CalculateQuote(BookingPriceQuoteRequest request, Vehicle vehicle, PromoCode? promo)
        {
            var days = CalculateDays(request.PickUpDate, request.DropOffDate);
            var insurancePerDay = GetInsurancePricePerDay(request.InsuranceType);
            var chauffeurPerDay = request.HasChauffeur ? ChauffeurPerDay : 0m;

            var basePrice = vehicle.PricePerDay * days;
            var insurancePrice = insurancePerDay * days;
            var chauffeurPrice = chauffeurPerDay * days;
            var subtotal = basePrice + insurancePrice + chauffeurPrice;

            decimal discount = 0m;
            bool promoValid = false;
            string? promoMessage = null;

            if (promo != null)
            {
                var (valid, message) = ValidatePromo(promo, subtotal);
                promoValid = valid;
                promoMessage = message;
                if (valid)
                {
                    discount = promo.DiscountType == DiscountTypeOption.Percentage
                        ? Math.Round(subtotal * (promo.DiscountValue / 100m))
                        : promo.DiscountValue;
                }
            }

            if (request.UseLoyaltyPoints)
                discount += LoyaltyPointsFlatDiscount;

            var total = Math.Max(0, subtotal - discount);

            return new BookingPriceQuoteResult
            {
                Days = days,
                BasePrice = basePrice,
                InsurancePrice = insurancePrice,
                ChauffeurPrice = chauffeurPrice,
                Subtotal = subtotal,
                DiscountAmount = discount,
                TotalPrice = total,
                PromoValid = promoValid,
                PromoMessage = promoMessage
            };
        }

        private static (bool valid, string message) ValidatePromo(PromoCode promo, decimal subtotal)
        {
            if (DateTime.UtcNow.Date > promo.ExpiryDate.Date)
                return (false, "Mã giảm giá đã hết hạn sử dụng.");

            if (promo.UsedCount >= promo.MaxUses)
                return (false, "Mã giảm giá đã đạt số lần sử dụng tối đa.");

            if (subtotal < promo.MinOrderAmount)
                return (false, $"Đơn hàng tối thiểu để áp dụng mã này là ${promo.MinOrderAmount}.");

            return (true, $"Áp dụng thành công: {promo.Description}");
        }

        public async Task<PromoCode?> ValidatePromoAsync(string code, decimal subtotal) =>
            await _promoCodes.GetByCodeAsync(code);

        public async Task<Booking> CreateBookingAsync(BookingCreateViewModel model, Vehicle vehicle, int? userAccountId)
        {
            PromoCode? promo = null;
            if (!string.IsNullOrWhiteSpace(model.PromoCode))
                promo = await _promoCodes.GetByCodeAsync(model.PromoCode);

            var quoteRequest = new BookingPriceQuoteRequest
            {
                VehicleId = model.VehicleId,
                PickUpDate = model.PickUpDate,
                DropOffDate = model.DropOffDate,
                InsuranceType = model.InsuranceType,
                HasChauffeur = model.HasChauffeur,
                PromoCode = model.PromoCode,
                UseLoyaltyPoints = model.UseLoyaltyPoints
            };

            var quote = CalculateQuote(quoteRequest, vehicle, promo);

            var booking = new Booking
            {
                VehicleId = vehicle.Id,
                UserAccountId = userAccountId,
                VehicleName = $"{vehicle.Brand} {vehicle.Model}",
                PickUpLocation = model.PickUpLocation,
                DropOffLocation = model.DropOffLocation,
                PickUpDate = model.PickUpDate,
                PickUpTime = model.PickUpTime,
                DropOffDate = model.DropOffDate,
                DropOffTime = model.DropOffTime,
                Days = quote.Days,
                OriginalPrice = vehicle.PricePerDay * quote.Days,
                TotalPrice = quote.TotalPrice,
                Status = BookingStatus.Pending,
                CustomerName = model.CustomerName,
                CustomerEmail = model.CustomerEmail,
                CustomerPhone = model.CustomerPhone,
                InsuranceType = model.InsuranceType,
                InsurancePrice = quote.InsurancePrice,
                HasChauffeur = model.HasChauffeur,
                ChauffeurPrice = quote.ChauffeurPrice,
                FlightNumber = model.PickUpLocation.Contains("Airport", StringComparison.OrdinalIgnoreCase) ? model.FlightNumber : null,
                WeddingTheme = model.WeddingTheme,
                CreatedAt = DateTime.UtcNow,
                PaymentMethod = model.PaymentMethod,
                PaymentStatus = model.PaymentMethod == PaymentMethodOption.Stripe ? PaymentStatusOption.Paid : PaymentStatusOption.Unpaid,
                PromoCodeId = quote.PromoValid ? promo?.Id : null,
                PromoApplied = quote.PromoValid ? promo?.Code : null,
                DiscountAmount = quote.DiscountAmount,
                LoyaltyPointsEarned = (int)Math.Floor((double)(quote.TotalPrice * 0.1m))
            };

            await _bookings.AddAsync(booking);

            if (quote.PromoValid && promo != null)
            {
                promo.UsedCount += 1;
            }

            // Mark vehicle as booked (mirrors the "Booked" status shown in the admin fleet view)
            vehicle.Status = VehicleStatus.Booked;

            await _bookings.SaveChangesAsync();
            return booking;
        }

        public Task<List<Booking>> GetAllAsync() => _bookings.GetAllWithDetailsAsync();

        public Task<Booking?> GetByIdAsync(int id) => _bookings.GetByIdAsync(id);

        public Task<List<Booking>> GetByUserAsync(int userAccountId) => _bookings.GetByUserAsync(userAccountId);

        public async Task UpdateStatusAsync(int bookingId, string status)
        {
            var booking = await _bookings.GetByIdAsync(bookingId);
            if (booking == null) return;
            booking.Status = status;

            if (status == BookingStatus.Cancelled)
            {
                var vehicle = await _vehicles.GetByIdAsync(booking.VehicleId);
                if (vehicle != null)
                {
                    vehicle.Status = VehicleStatus.Available;
                    vehicle.Available = true;
                }
            }

            await _bookings.SaveChangesAsync();
        }

        public async Task UpdatePaymentStatusAsync(int bookingId, string paymentStatus)
        {
            var booking = await _bookings.GetByIdAsync(bookingId);
            if (booking == null) return;
            booking.PaymentStatus = paymentStatus;
            await _bookings.SaveChangesAsync();
        }
    }
}
