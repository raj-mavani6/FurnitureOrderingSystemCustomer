using FurnitureOrderingSystemCustomer.Data;
using FurnitureOrderingSystemCustomer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FurnitureOrderingSystemCustomer.Controllers
{
    [Authorize]
    public class CouponController : Microsoft.AspNetCore.Mvc.Controller
    {
        private readonly ApplicationDbContext _context;

        public CouponController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var currentDate = DateTime.Now;
            
            var coupons = await _context.Coupons
                .Where(c => c.IsActive && c.ExpiryDate > currentDate)
                .OrderBy(c => c.ExpiryDate)
                .ToListAsync();

            return View(coupons);
        }

        [HttpPost]
        public async Task<IActionResult> ValidateCoupon(string code, decimal orderAmount)
        {
            var currentDate = DateTime.Now;

            var coupon = await _context.Coupons
                .FirstOrDefaultAsync(c => c.Code == code && c.IsActive && 
                                          c.StartDate <= currentDate && 
                                          c.ExpiryDate > currentDate);

            if (coupon == null)
            {
                return Json(new { success = false, message = "Invalid or expired coupon code." });
            }

            if (coupon.UsageLimit > 0 && coupon.UsedCount >= coupon.UsageLimit)
            {
                return Json(new { success = false, message = "This coupon has reached its usage limit." });
            }

            if (orderAmount < coupon.MinOrderAmount)
            {
                return Json(new { success = false, message = $"Minimum order amount of ₹{coupon.MinOrderAmount:N0} required." });
            }

            decimal discount = 0;
            if (coupon.DiscountType == "Percentage")
            {
                discount = (orderAmount * coupon.DiscountValue) / 100;
                if (coupon.MaxDiscount.HasValue && discount > coupon.MaxDiscount.Value)
                {
                    discount = coupon.MaxDiscount.Value;
                }
            }
            else
            {
                discount = coupon.DiscountValue;
            }

            return Json(new { 
                success = true, 
                discount = discount, 
                message = $"Coupon applied! You saved ₹{discount:N0}" 
            });
        }
    }
}
