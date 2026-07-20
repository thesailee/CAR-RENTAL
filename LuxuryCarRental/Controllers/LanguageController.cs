using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;

namespace LuxuryCarRental.Controllers
{
    // Handles switching the site language between Vietnamese ("vi") and English ("en").
    // The choice is persisted in a cookie read by the RequestLocalization middleware in Program.cs.
    public class LanguageController : Controller
    {
        [HttpGet]
        public IActionResult SetLanguage(string culture, string? returnUrl = "/")
        {
            Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
                new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1), IsEssential = true }
            );

            if (string.IsNullOrWhiteSpace(returnUrl) || !Url.IsLocalUrl(returnUrl))
                returnUrl = "/";

            return LocalRedirect(returnUrl);
        }
    }
}
