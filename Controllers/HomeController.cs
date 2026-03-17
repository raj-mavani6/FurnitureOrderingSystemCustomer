using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FurnitureOrderingSystemCustomer.Data;
using FurnitureOrderingSystemCustomer.Models;

namespace FurnitureOrderingSystemCustomer.Controller
{
    public class HomeController : Microsoft.AspNetCore.Mvc.Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _context.Categories
                .Where(c => c.IsActive)
                .Take(6)
                .ToListAsync();

            var featuredFurniture = await _context.Furnitures
                .Include(f => f.Category)
                .Where(f => f.IsAvailable && f.Stock > 0)
                .Take(8)
                .ToListAsync();

            ViewBag.Categories = categories!;
            ViewBag.FeaturedFurniture = featuredFurniture!;

            return View();
        }

        public async Task<IActionResult> Products(int? categoryId, string? search)
        {
            var query = _context.Furnitures
                .Include(f => f.Category)
                .Where(f => f.IsAvailable);

            if (categoryId.HasValue)
            {
                query = query.Where(f => f.CategoryId == categoryId.Value);
            }

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(f =>
                    (f.Name ?? "").Contains(search) ||
                    (f.Description ?? "").Contains(search));
            }

            var products = await query.ToListAsync();
            var categories = await _context.Categories
                .Where(c => c.IsActive)
                .ToListAsync();

            ViewBag.Categories = categories!;
            ViewBag.CurrentCategory = categoryId;
            ViewBag.SearchTerm = search;

            return View(products);
        }

        public async Task<IActionResult> ProductDetails(int id)
        {
            var furniture = await _context.Furnitures
                .Include(f => f.Category)
                .FirstOrDefaultAsync(f => f.Id == id && f.IsAvailable);

            if (furniture == null)
            {
                return NotFound();
            }

            // Get related products from same category
            var relatedProducts = await _context.Furnitures
                .Include(f => f.Category)
                .Where(f => f.CategoryId == furniture.CategoryId && 
                           f.Id != furniture.Id && 
                           f.IsAvailable)
                .Take(4)
                .ToListAsync();

            // Get approved reviews for this product
            var reviews = await _context.Reviews
                .Include(r => r.Customer)
                .Where(r => r.FurnitureId == id && r.IsApproved)
                .OrderByDescending(r => r.CreatedAt)
                .Take(10)
                .ToListAsync();

            // Calculate average rating
            var averageRating = reviews.Any() ? reviews.Average(r => r.Rating) : 0;
            var totalReviews = reviews.Count;

            ViewBag.RelatedProducts = relatedProducts!;
            ViewBag.Reviews = reviews;
            ViewBag.AverageRating = averageRating;
            ViewBag.TotalReviews = totalReviews;

            return View(furniture);
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult TermsOfService()
        {
            return View();
        }
    }
}
