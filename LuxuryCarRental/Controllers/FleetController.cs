using LuxuryCarRental.Services;
using LuxuryCarRental.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace LuxuryCarRental.Controllers
{
    // Corresponds to VehicleList.tsx
    public class FleetController : BaseController
    {
        private readonly IVehicleService _vehicleService;
        private readonly IReviewService _reviewService;
        private readonly IAccountService _accountService;

        public FleetController(IVehicleService vehicleService, IReviewService reviewService, IAccountService accountService)
        {
            _vehicleService = vehicleService;
            _reviewService = reviewService;
            _accountService = accountService;
        }

        // GET: /Fleet
        public async Task<IActionResult> Index(string? category, decimal? maxPrice, bool? availableOnly)
        {
            var vehicles = await _vehicleService.SearchAsync(category, maxPrice, availableOnly);
            var vm = new FleetListViewModel
            {
                Vehicles = vehicles,
                SelectedCategory = category,
                MaxPrice = maxPrice,
                AvailableOnly = availableOnly ?? false
            };
            return View(vm);
        }

        // GET: /Fleet/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var vehicle = await _vehicleService.GetWithDetailsAsync(id);
            if (vehicle == null) return NotFound();

            var reviews = await _reviewService.GetByVehicleAsync(id);

            bool isWishlisted = false;
            if (IsLoggedIn)
            {
                var wishlist = await _accountService.GetWishlistVehiclesAsync(CurrentUserId!.Value);
                isWishlisted = wishlist.Any(v => v.Id == id);
            }

            var vm = new VehicleDetailsViewModel
            {
                Vehicle = vehicle,
                Reviews = reviews,
                IsWishlisted = isWishlisted
            };
            return View(vm);
        }

        // POST: /Fleet/ToggleWishlist/5
        [HttpPost]
        public async Task<IActionResult> ToggleWishlist(int id)
        {
            if (!IsLoggedIn)
                return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("Details", new { id }) });

            await _accountService.ToggleWishlistAsync(CurrentUserId!.Value, id);
            return RedirectToAction("Details", new { id });
        }

        // POST: /Fleet/Review/5
        [HttpPost]
        public async Task<IActionResult> AddReview(int vehicleId, string customerName, int rating, string comment)
        {
            var review = new Models.Review
            {
                VehicleId = vehicleId,
                UserAccountId = CurrentUserId,
                CustomerName = customerName,
                Rating = rating,
                Comment = comment,
                Date = DateTime.UtcNow
            };
            await _reviewService.AddAsync(review);
            return RedirectToAction("Details", new { id = vehicleId });
        }
    }
}
