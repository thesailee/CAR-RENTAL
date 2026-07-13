using LuxuryCarRental.Models;
using LuxuryCarRental.Services;
using LuxuryCarRental.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace LuxuryCarRental.Controllers
{
    // Corresponds to AdminPortal.tsx
    // Simple role check (no ASP.NET Identity / [Authorize]): redirects to login if not an Admin session user.
    public class AdminController : BaseController
    {
        private readonly IVehicleService _vehicleService;
        private readonly IBookingService _bookingService;
        private readonly IPromoCodeService _promoCodeService;
        private readonly IDriverService _driverService;
        private readonly IBlogService _blogService;
        private readonly IAccountService _accountService;
        private readonly Repositories.IUserAccountRepository _userAccountRepository;

        public AdminController(
            IVehicleService vehicleService,
            IBookingService bookingService,
            IPromoCodeService promoCodeService,
            IDriverService driverService,
            IBlogService blogService,
            IAccountService accountService,
            Repositories.IUserAccountRepository userAccountRepository)
        {
            _vehicleService = vehicleService;
            _bookingService = bookingService;
            _promoCodeService = promoCodeService;
            _driverService = driverService;
            _blogService = blogService;
            _accountService = accountService;
            _userAccountRepository = userAccountRepository;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (!IsLoggedIn || !IsAdmin)
            {
                context.Result = RedirectToAction("Login", "Account", new { returnUrl = "/Admin" });
                return;
            }
            base.OnActionExecuting(context);
        }

        // GET: /Admin  (Dashboard)
        public async Task<IActionResult> Index()
        {
            var vehicles = await _vehicleService.GetAllAsync();
            var bookings = await _bookingService.GetAllAsync();
            var drivers = await _driverService.GetAllAsync();
            var accounts = await _userAccountRepository.GetAllAsync();

            var vm = new AdminDashboardViewModel
            {
                TotalVehicles = vehicles.Count,
                AvailableVehicles = vehicles.Count(v => v.Status == VehicleStatus.Available),
                TotalBookings = bookings.Count,
                PendingBookings = bookings.Count(b => b.Status == BookingStatus.Pending),
                TotalRevenue = bookings.Where(b => b.PaymentStatus == PaymentStatusOption.Paid).Sum(b => b.TotalPrice),
                TotalCustomers = accounts.Count(a => a.Role == UserRole.Customer),
                PendingDriverApplications = drivers.Count(d => d.Status == DriverApplicationStatus.Pending),
                RecentBookings = bookings.Take(10).ToList()
            };
            return View(vm);
        }

        // ---------- Vehicles ----------
        public async Task<IActionResult> Vehicles()
        {
            var vehicles = await _vehicleService.GetAllAsync();
            return View(vehicles);
        }

        [HttpGet]
        public IActionResult VehicleCreate() => View("VehicleForm", new VehicleFormViewModel());

        [HttpGet]
        public async Task<IActionResult> VehicleEdit(int id)
        {
            var vehicle = await _vehicleService.GetByIdAsync(id);
            if (vehicle == null) return NotFound();
            var vm = new VehicleFormViewModel
            {
                Vehicle = vehicle,
                FeaturesText = string.Join('\n', vehicle.FeatureList)
            };
            return View("VehicleForm", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VehicleSave(VehicleFormViewModel model)
        {
            if (!ModelState.IsValid) return View("VehicleForm", model);

            model.Vehicle.FeatureList = (model.FeaturesText ?? string.Empty)
                .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList();

            if (model.Vehicle.Id == 0)
                await _vehicleService.CreateAsync(model.Vehicle);
            else
                await _vehicleService.UpdateAsync(model.Vehicle);

            return RedirectToAction("Vehicles");
        }

        [HttpPost]
        public async Task<IActionResult> VehicleDelete(int id)
        {
            await _vehicleService.DeleteAsync(id);
            return RedirectToAction("Vehicles");
        }

        [HttpPost]
        public async Task<IActionResult> VehicleAddMaintenance(int vehicleId, string type, decimal cost, string description)
        {
            await _vehicleService.AddMaintenanceLogAsync(new MaintenanceLog
            {
                VehicleId = vehicleId,
                Type = type,
                Cost = cost,
                Description = description,
                Date = DateTime.UtcNow
            });
            return RedirectToAction("VehicleEdit", new { id = vehicleId });
        }

        // ---------- Bookings ----------
        public async Task<IActionResult> Bookings()
        {
            var bookings = await _bookingService.GetAllAsync();
            return View(bookings);
        }

        [HttpPost]
        public async Task<IActionResult> BookingUpdateStatus(int id, string status)
        {
            await _bookingService.UpdateStatusAsync(id, status);
            return RedirectToAction("Bookings");
        }

        [HttpPost]
        public async Task<IActionResult> BookingUpdatePayment(int id, string paymentStatus)
        {
            await _bookingService.UpdatePaymentStatusAsync(id, paymentStatus);
            return RedirectToAction("Bookings");
        }

        // ---------- Promo Codes ----------
        public async Task<IActionResult> Promos()
        {
            var promos = await _promoCodeService.GetAllAsync();
            return View(promos);
        }

        [HttpGet]
        public IActionResult PromoCreate() => View("PromoForm", new PromoCodeFormViewModel());

        [HttpGet]
        public async Task<IActionResult> PromoEdit(int id)
        {
            var promo = await _promoCodeService.GetByIdAsync(id);
            if (promo == null) return NotFound();
            return View("PromoForm", new PromoCodeFormViewModel { PromoCode = promo });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PromoSave(PromoCodeFormViewModel model)
        {
            if (!ModelState.IsValid) return View("PromoForm", model);

            if (model.PromoCode.Id == 0)
                await _promoCodeService.CreateAsync(model.PromoCode);
            else
                await _promoCodeService.UpdateAsync(model.PromoCode);

            return RedirectToAction("Promos");
        }

        [HttpPost]
        public async Task<IActionResult> PromoDelete(int id)
        {
            await _promoCodeService.DeleteAsync(id);
            return RedirectToAction("Promos");
        }

        // ---------- Driver Applications ----------
        public async Task<IActionResult> Drivers()
        {
            var drivers = await _driverService.GetAllAsync();
            return View(drivers);
        }

        [HttpPost]
        public async Task<IActionResult> DriverUpdateStatus(int id, string status)
        {
            await _driverService.UpdateStatusAsync(id, status);
            return RedirectToAction("Drivers");
        }

        // ---------- Blog (CMS) ----------
        public async Task<IActionResult> Blogs()
        {
            var posts = await _blogService.GetAllAsync();
            return View(posts);
        }

        [HttpGet]
        public IActionResult BlogCreate() => View("BlogForm", new BlogPostFormViewModel());

        [HttpGet]
        public async Task<IActionResult> BlogEdit(int id)
        {
            var post = await _blogService.GetByIdAsync(id);
            if (post == null) return NotFound();
            return View("BlogForm", new BlogPostFormViewModel { BlogPost = post });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BlogSave(BlogPostFormViewModel model)
        {
            if (!ModelState.IsValid) return View("BlogForm", model);

            if (model.BlogPost.Id == 0)
                await _blogService.CreateAsync(model.BlogPost);
            else
                await _blogService.UpdateAsync(model.BlogPost);

            return RedirectToAction("Blogs");
        }

        [HttpPost]
        public async Task<IActionResult> BlogDelete(int id)
        {
            await _blogService.DeleteAsync(id);
            return RedirectToAction("Blogs");
        }

        // ---------- Accounts ----------
        public async Task<IActionResult> Accounts()
        {
            var accounts = await _userAccountRepository.GetAllAsync();
            return View(accounts);
        }
    }
}
