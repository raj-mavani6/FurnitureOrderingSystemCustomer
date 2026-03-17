using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FurnitureOrderingSystemCustomer.Data;

namespace FurnitureOrderingSystemCustomer.Controller
{
    public class ComboController : Microsoft.AspNetCore.Mvc.Controller
    {
        private readonly ApplicationDbContext _context;

        public ComboController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var combos = await _context.Combos
                .Include(c => c.ComboItems)
                    .ThenInclude(ci => ci.Furniture)
                .Where(c => c.IsActive)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            return View(combos);
        }

        public async Task<IActionResult> Details(int id)
        {
            var combo = await _context.Combos
                .Include(c => c.ComboItems)
                    .ThenInclude(ci => ci.Furniture)
                        .ThenInclude(f => f.Category)
                .FirstOrDefaultAsync(c => c.Id == id && c.IsActive);

            if (combo == null)
            {
                return NotFound();
            }

            // Get other active combos for "You may also like" section
            var otherCombos = await _context.Combos
                .Include(c => c.ComboItems)
                .Where(c => c.IsActive && c.Id != id)
                .Take(3)
                .ToListAsync();

            ViewBag.OtherCombos = otherCombos;

            return View(combo);
        }
    }
}
