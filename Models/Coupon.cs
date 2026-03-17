using System.ComponentModel.DataAnnotations;

namespace FurnitureOrderingSystemCustomer.Models
{
    public class Coupon
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Code { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        [Required]
        [MaxLength(20)]
        public string DiscountType { get; set; } = "Percentage"; // "Percentage" or "Fixed"

        [Required]
        public decimal DiscountValue { get; set; }

        public decimal MinOrderAmount { get; set; } = 0;

        public decimal? MaxDiscount { get; set; }

        public DateTime StartDate { get; set; } = DateTime.Now;

        public DateTime ExpiryDate { get; set; }

        public int UsageLimit { get; set; } = 0; // 0 = Unlimited

        public int UsedCount { get; set; } = 0;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
