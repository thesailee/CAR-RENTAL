using System.ComponentModel.DataAnnotations;

namespace LuxuryCarRental.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Vui long nhap email"), EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui long nhap mat khau")]
        public string Password { get; set; } = string.Empty;
    }

    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Vui long nhap ho ten")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui long nhap email"), EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui long nhap mat khau"), MinLength(6, ErrorMessage = "Mat khau toi thieu 6 ky tu")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui long xac nhan mat khau"), Compare(nameof(Password), ErrorMessage = "Mat khau xac nhan khong khop")]
        public string ConfirmPassword { get; set; } = string.Empty;

        public string? Phone { get; set; }
    }

    public class ProfileViewModel
    {
        public Models.UserAccount User { get; set; } = null!;
        public List<Models.Booking> Bookings { get; set; } = new();
        public List<Models.Vehicle> Wishlist { get; set; } = new();
    }
}
