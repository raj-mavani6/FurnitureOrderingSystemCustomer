using FurnitureOrderingSystemCustomer.Data;
using FurnitureOrderingSystemCustomer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FurnitureOrderingSystemCustomer.Controllers
{
    [Authorize]
    public class ReviewController : Microsoft.AspNetCore.Mvc.Controller
    {
        private readonly ApplicationDbContext _context;

        public ReviewController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: My Reviews
        public async Task<IActionResult> MyReviews()
        {
            var customerId = GetCustomerId();

            var reviews = await _context.Reviews
                .Include(r => r.Furniture)
                .ThenInclude(f => f.Category)
                .Where(r => r.CustomerId == customerId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            return View(reviews);
        }

        // GET: Create Review
        public async Task<IActionResult> Create(int furnitureId)
        {
            var customerId = GetCustomerId();

            var furniture = await _context.Furnitures
                .Include(f => f.Category)
                .FirstOrDefaultAsync(f => f.Id == furnitureId);

            if (furniture == null)
            {
                TempData["ErrorMessage"] = "Product not found.";
                return RedirectToAction("Products", "Home");
            }

            // Check if user has already reviewed this product
            var existingReview = await _context.Reviews
                .FirstOrDefaultAsync(r => r.CustomerId == customerId && r.FurnitureId == furnitureId);

            if (existingReview != null)
            {
                TempData["ErrorMessage"] = "You have already reviewed this product.";
                return RedirectToAction("ProductDetails", "Home", new { id = furnitureId });
            }

            ViewBag.Furniture = furniture;
            return View(new Review { FurnitureId = furnitureId });
        }

        // POST: Create Review
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Review review)
        {
            var customerId = GetCustomerId();
            review.CustomerId = customerId;
            review.CreatedAt = DateTime.Now;
            review.IsApproved = true;

            // Remove validation for navigation properties
            ModelState.Remove("Customer");
            ModelState.Remove("Furniture");

            if (!ModelState.IsValid)
            {
                var furniture = await _context.Furnitures
                    .Include(f => f.Category)
                    .FirstOrDefaultAsync(f => f.Id == review.FurnitureId);
                ViewBag.Furniture = furniture;
                return View(review);
            }

            // Check for duplicate review
            var existingReview = await _context.Reviews
                .FirstOrDefaultAsync(r => r.CustomerId == customerId && r.FurnitureId == review.FurnitureId);

            if (existingReview != null)
            {
                TempData["ErrorMessage"] = "You have already reviewed this product.";
                return RedirectToAction("ProductDetails", "Home", new { id = review.FurnitureId });
            }

            try
            {
                _context.Reviews.Add(review);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Thank you for your review!";
                return RedirectToAction("ProductDetails", "Home", new { id = review.FurnitureId });
            }
            catch
            {
                TempData["ErrorMessage"] = "An error occurred while submitting your review.";
                return RedirectToAction("ProductDetails", "Home", new { id = review.FurnitureId });
            }
        }

        // DELETE: Delete Review
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var customerId = GetCustomerId();
            var review = await _context.Reviews
                .FirstOrDefaultAsync(r => r.Id == id && r.CustomerId == customerId);

            if (review == null)
            {
                TempData["ErrorMessage"] = "Review not found.";
                return RedirectToAction("MyReviews");
            }

            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Review deleted successfully.";
            return RedirectToAction("MyReviews");
        }

        private int GetCustomerId()
        {
            return int.Parse(User.FindFirst("CustomerId")?.Value ?? "0");
        }
    }
}
