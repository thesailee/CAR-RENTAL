using Microsoft.AspNetCore.Mvc;

namespace LuxuryCarRental.Controllers
{
    // Provides simple session-based "logged in user" helpers.
    // No ASP.NET Core Identity is used, per the assignment's requirements -
    // the session simply stores the UserAccountId + Role after a successful plain-text login.
    public class BaseController : Controller
    {
        protected const string SessionUserId = "UserAccountId";
        protected const string SessionUserName = "UserFullName";
        protected const string SessionUserRole = "UserRole";

        protected int? CurrentUserId =>
            HttpContext.Session.GetInt32(SessionUserId);

        protected string? CurrentUserRole =>
            HttpContext.Session.GetString(SessionUserRole);

        protected bool IsLoggedIn => CurrentUserId.HasValue;

        protected bool IsAdmin => CurrentUserRole == Models.UserRole.Admin;

        protected void SignIn(Models.UserAccount user)
        {
            HttpContext.Session.SetInt32(SessionUserId, user.Id);
            HttpContext.Session.SetString(SessionUserName, user.FullName);
            HttpContext.Session.SetString(SessionUserRole, user.Role);
        }

        protected void SignOut()
        {
            HttpContext.Session.Clear();
        }
    }
}
