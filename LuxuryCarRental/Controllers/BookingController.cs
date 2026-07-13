using LuxuryCarRental.Models;
using LuxuryCarRental.Services;
using LuxuryCarRental.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace LuxuryCarRental.Controllers
{
    // Corresponds to BookingForm.tsx
    public class BookingController : BaseController
    {
        private readonly IVehicleService _vehicleService;
        private readonly IBookingService _bookingService;
        private readonly IPromoCodeService _promoCodeService;

        public BookingController(IVehicleService vehicleService, IBookingService bookingService, IPromoCodeService promoCodeService)
        {
            _vehicleService = vehicleService;
            _bookingService = bookingService;
            _promoCodeService = promoCodeService;
        }

        // GET: /Booking/Create?vehicleId=5
        public async Task<IActionResult> Create(int? vehicleId)
        {
            var vehicles = await _vehicleService.SearchAsync(null, null, true);
            var vm = new BookingCreateViewModel
            {
                AvailableVehicles = vehicles,
                VehicleId = vehicleId ?? (vehicles.FirstOrDefault()?.Id ?? 0)
            };
            return View(vm);
        }

        // POST: /Booking/Quote  (AJAX price calculator, mirrors calculateSubtotal/calculateDiscount/calculateTotal)
        [HttpPost]
        public async Task<IActionResult> Quote([FromBody] BookingPriceQuoteRequest request)
        {
            var vehicle = await _vehicleService.GetByIdAsync(request.VehicleId);
            if (vehicle == null) return NotFound();

            PromoCode? promo = null;
            if (!string.IsNullOrWhiteSpace(request.PromoCode))
                promo = await _promoCodeService.GetAllAsync().ContinueWith(t => t.Result.FirstOrDefault(p => p.Code.ToUpper() == request.PromoCode!.ToUpper()));

            var quote = _bookingService.CalculateQuote(request, vehicle, promo);
            return Json(quote);
        }

        // POST: /Booking/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookingCreateViewModel model)
        {
            var vehicle = await _vehicleService.GetByIdAsync(model.VehicleId);
            if (vehicle == null)
            {
                ModelState.AddModelError("", "Xe khong ton tai.");
            }

            if (!ModelState.IsValid || vehicle == null)
            {
                model.AvailableVehicles = await _vehicleService.SearchAsync(null, null, true);
                return View(model);
            }

            var booking = await _bookingService.CreateBookingAsync(model, vehicle, CurrentUserId);
            return RedirectToAction("Confirmation", new { id = booking.Id });
        }

        // GET: /Booking/Confirmation/5
        public async Task<IActionResult> Confirmation(int id)
        {
            var booking = await _bookingService.GetByIdAsync(id);
            if (booking == null) return NotFound();
            return View(booking);
        }

        // GET: /Booking/MyBookings
        public async Task<IActionResult> MyBookings()
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");
            var bookings = await _bookingService.GetByUserAsync(CurrentUserId!.Value);
            return View(bookings);
        }

        // POST: /Booking/Cancel/5
        [HttpPost]
        public async Task<IActionResult> Cancel(int id)
        {
            await _bookingService.UpdateStatusAsync(id, BookingStatus.Cancelled);
            return RedirectToAction("MyBookings");
        }
    }
}
