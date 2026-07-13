using LuxuryCarRental.Models;
using LuxuryCarRental.Services;
using Microsoft.AspNetCore.Mvc;

namespace LuxuryCarRental.Controllers
{
    // Corresponds to BecomeDriver.tsx
    public class DriverController : BaseController
    {
        private readonly IDriverService _driverService;

        public DriverController(IDriverService driverService)
        {
            _driverService = driverService;
        }

        [HttpGet]
        public IActionResult Apply() => View(new DriverApplication());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Apply(DriverApplication model)
        {
            if (!ModelState.IsValid) return View(model);

            await _driverService.SubmitApplicationAsync(model);
            TempData["SuccessMessage"] = "Cam on ban da dang ky lam tai xe! Chung toi se lien he som.";
            return RedirectToAction("Apply");
        }
    }
}
