using System.ComponentModel.DataAnnotations;
using LuxuryCarRental.Models;

namespace LuxuryCarRental.ViewModels
{
    // Powers the BookingController Create GET/POST actions (mirrors BookingForm.tsx)
    public class BookingCreateViewModel
    {
        public List<Vehicle> AvailableVehicles { get; set; } = new();

        [Required(ErrorMessage = "Vui long chon xe")]
        public int VehicleId { get; set; }

        [Required(ErrorMessage = "Vui long nhap diem don xe")]
        public string PickUpLocation { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui long nhap diem tra xe")]
        public string DropOffLocation { get; set; } = string.Empty;

        [Required, DataType(DataType.Date)]
        public DateTime PickUpDate { get; set; } = DateTime.Today;

        public string PickUpTime { get; set; } = "09:00";

        [Required, DataType(DataType.Date)]
        public DateTime DropOffDate { get; set; } = DateTime.Today.AddDays(1);

        public string DropOffTime { get; set; } = "09:00";

        [Required(ErrorMessage = "Vui long nhap ho ten")]
        public string CustomerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui long nhap email"), EmailAddress]
        public string CustomerEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui long nhap so dien thoai")]
        public string CustomerPhone { get; set; } = string.Empty;

        public string InsuranceType { get; set; } = InsuranceOption.Basic;

        public bool HasChauffeur { get; set; }

        public string? FlightNumber { get; set; }

        public string? WeddingTheme { get; set; }

        public string PaymentMethod { get; set; } = PaymentMethodOption.Cash;

        public string? PromoCode { get; set; }

        public bool UseLoyaltyPoints { get; set; }

        // Calculated preview values (filled server-side before rendering, e.g. via AJAX endpoint or on submit)
        public int Days { get; set; }
        public decimal Subtotal { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TotalPrice { get; set; }
        public string? PromoMessage { get; set; }
        public bool PromoValid { get; set; }
    }

    public class BookingPriceQuoteRequest
    {
        public int VehicleId { get; set; }
        public DateTime PickUpDate { get; set; }
        public DateTime DropOffDate { get; set; }
        public string InsuranceType { get; set; } = InsuranceOption.Basic;
        public bool HasChauffeur { get; set; }
        public string? PromoCode { get; set; }
        public bool UseLoyaltyPoints { get; set; }
    }

    public class BookingPriceQuoteResult
    {
        public int Days { get; set; }
        public decimal BasePrice { get; set; }
        public decimal InsurancePrice { get; set; }
        public decimal ChauffeurPrice { get; set; }
        public decimal Subtotal { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TotalPrice { get; set; }
        public bool PromoValid { get; set; }
        public string? PromoMessage { get; set; }
    }
}
