using LuxuryCarRental.Services;
using Microsoft.AspNetCore.Mvc;

namespace LuxuryCarRental.Controllers
{
    // Corresponds to CMSContent.tsx (public-facing blog reading)
    public class BlogController : BaseController
    {
        private readonly IBlogService _blogService;

        public BlogController(IBlogService blogService)
        {
            _blogService = blogService;
        }

        public async Task<IActionResult> Index()
        {
            var posts = await _blogService.GetAllAsync();
            return View(posts.OrderByDescending(p => p.Date).ToList());
        }

        public async Task<IActionResult> Details(int id)
        {
            var post = await _blogService.GetByIdAsync(id);
            if (post == null) return NotFound();
            return View(post);
        }
    }
}
