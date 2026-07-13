using LuxuryCarRental.Services;
using LuxuryCarRental.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace LuxuryCarRental.Controllers
{
    // Corresponds to AuthModal.tsx (Login/Register) + UserAccountSection.tsx (Profile/Wishlist)
    public class AccountController : BaseController
    {
        private readonly IAuthService _authService;
        private readonly IAccountService _accountService;
        private readonly IBookingService _bookingService;

        public AccountController(IAuthService authService, IAccountService accountService, IBookingService bookingService)
        {
            _authService = authService;
            _accountService = accountService;
            _bookingService = bookingService;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _authService.LoginAsync(model.Email, model.Password);
            if (user == null)
            {
                ModelState.AddModelError("", "Email hoac mat khau khong dung.");
                return View(model);
            }

            SignIn(user);

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return user.Role == Models.UserRole.Admin
                ? RedirectToAction("Index", "Admin")
                : RedirectToAction("Profile");
        }

        [HttpGet]
        public IActionResult Register() => View(new RegisterViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var (success, error, user) = await _authService.RegisterAsync(model.FullName, model.Email, model.Password, model.Phone);
            if (!success || user == null)
            {
                ModelState.AddModelError("", error ?? "Dang ky khong thanh cong.");
                return View(model);
            }

            SignIn(user);
            return RedirectToAction("Profile");
        }

        [HttpPost]
        public IActionResult Logout()
        {
            SignOut();
            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> Profile()
        {
            if (!IsLoggedIn) return RedirectToAction("Login");

            var user = await _accountService.GetWithWishlistAsync(CurrentUserId!.Value);
            if (user == null) return RedirectToAction("Login");

            var vm = new ProfileViewModel
            {
                User = user,
                Bookings = await _bookingService.GetByUserAsync(user.Id),
                Wishlist = user.Wishlist.Select(w => w.Vehicle!).ToList()
            };
            return View(vm);
        }
    }
}
