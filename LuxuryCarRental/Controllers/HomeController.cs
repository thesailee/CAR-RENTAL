using LuxuryCarRental.Repositories;
using LuxuryCarRental.Services;
using Microsoft.AspNetCore.Mvc;

namespace LuxuryCarRental.Controllers
{
    public class HomeController : BaseController
    {
        private readonly IVehicleService _vehicleService;
        private readonly IBlogService _blogService;
        private readonly ITestimonialRepository _testimonials;

        public HomeController(IVehicleService vehicleService, IBlogService blogService, ITestimonialRepository testimonials)
        {
            _vehicleService = vehicleService;
            _blogService = blogService;
            _testimonials = testimonials;
        }

        public async Task<IActionResult> Index()
        {
            var vehicles = await _vehicleService.GetAllAsync();
            ViewBag.FeaturedVehicles = vehicles.Take(3).ToList();
            ViewBag.LatestPosts = (await _blogService.GetAllAsync()).Take(3).ToList();
            ViewBag.Testimonials = await _testimonials.GetAllAsync();
            return View();
        }

        public IActionResult Services() => View();

        public IActionResult Error() => View();
    }
}
