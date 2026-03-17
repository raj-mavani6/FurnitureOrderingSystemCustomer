using System.ComponentModel.DataAnnotations;

namespace FurnitureOrderingSystemCustomer.Models
{
    public class CheckoutViewModel
    {
        public List<CartItem> CartItems { get; set; } = [];
        public Customer? Customer { get; set; }
        public decimal TotalAmount { get; set; }

        [Required(ErrorMessage = "Delivery address is required")]
        [StringLength(500, ErrorMessage = "Address cannot exceed 500 characters")]
        [Display(Name = "Delivery Address")]
        public string DeliveryAddress { get; set; } = string.Empty;

        [Required(ErrorMessage = "City is required")]
        [StringLength(100, ErrorMessage = "City cannot exceed 100 characters")]
        [Display(Name = "City")]
        public string DeliveryCity { get; set; } = string.Empty;

        [Required(ErrorMessage = "Postal code is required")]
        [StringLength(10, ErrorMessage = "Postal code cannot exceed 10 characters")]
        [Display(Name = "Postal Code")]
        public string DeliveryPostalCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Contact phone is required")]
        [StringLength(15, ErrorMessage = "Phone number cannot exceed 15 characters")]
        [Phone(ErrorMessage = "Please enter a valid phone number")]
        [Display(Name = "Contact Phone")]
        public string ContactPhone { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Notes cannot exceed 1000 characters")]
        [Display(Name = "Special Instructions")]
        public string? Notes { get; set; }

        [Display(Name = "Preferred Delivery Date")]
        [DataType(DataType.Date)]
        public DateTime? PreferredDeliveryDate { get; set; }

        public string? CouponCode { get; set; }
        public decimal CouponDiscount { get; set; } = 0;
    }
}
