using FurnitureOrderingSystemCustomer.Data;
using FurnitureOrderingSystemCustomer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FurnitureOrderingSystemCustomer.Controllers
{
    [Authorize]
    public class CartController : Microsoft.AspNetCore.Mvc.Controller
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var customerId = GetCustomerId();
            var cartItems = await _context.CartItems
                .Include(ci => ci.Furniture)
                .ThenInclude(f => f.Category)
                .Where(ci => ci.CustomerId == customerId)
                .ToListAsync();

            return View(cartItems);
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(int furnitureId, int quantity = 1)
        {
            var customerId = GetCustomerId();

            var furniture = await _context.Furnitures
                .FirstOrDefaultAsync(f => f.Id == furnitureId && f.IsAvailable);

            if (furniture == null || furniture.Stock < quantity)
            {
                TempData["ErrorMessage"] = "Product not available or insufficient stock.";
                return RedirectToAction("ProductDetails", "Home", new { id = furnitureId });
            }

            var existingCartItem = await _context.CartItems
                .FirstOrDefaultAsync(ci => ci.CustomerId == customerId && ci.FurnitureId == furnitureId);

            if (existingCartItem != null)
            {
                existingCartItem.Quantity += quantity;
                _context.CartItems.Update(existingCartItem);
            }
            else
            {
                var cartItem = new CartItem
                {
                    CustomerId = customerId,
                    FurnitureId = furnitureId,
                    Quantity = quantity,
                    UnitPrice = furniture.Price
                    // CreatedAt will be set automatically by default value
                };
                _context.CartItems.Add(cartItem);
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Product added to cart successfully!";

            return RedirectToAction("ProductDetails", "Home", new { id = furnitureId });
        }

        [HttpPost]
        public async Task<IActionResult> AddComboToCart(int comboId)
        {
            try
            {
                var customerId = GetCustomerId();

                // Get the combo with its items
                var combo = await _context.Combos
                    .Include(c => c.ComboItems)
                        .ThenInclude(ci => ci.Furniture)
                    .FirstOrDefaultAsync(c => c.Id == comboId && c.IsActive);

                if (combo == null)
                {
                    TempData["ErrorMessage"] = "Combo not found or not available.";
                    return RedirectToAction("Index", "Combo");
                }

                if (!combo.ComboItems.Any())
                {
                    TempData["ErrorMessage"] = "This combo package contains no items.";
                    return RedirectToAction("Details", "Combo", new { id = comboId });
                }

                // Check stock for all items
                foreach (var comboItem in combo.ComboItems)
                {
                    if (comboItem.Furniture.Stock < comboItem.Quantity)
                    {
                        TempData["ErrorMessage"] = $"Insufficient stock for {comboItem.Furniture.Name}.";
                        return RedirectToAction("Details", "Combo", new { id = comboId });
                    }
                }

                // Add all combo items to cart
                foreach (var comboItem in combo.ComboItems)
                {
                    var existingCartItem = await _context.CartItems
                        .FirstOrDefaultAsync(ci => ci.CustomerId == customerId && ci.FurnitureId == comboItem.FurnitureId);

                    if (existingCartItem != null)
                    {
                        existingCartItem.Quantity += comboItem.Quantity;
                        _context.CartItems.Update(existingCartItem);
                    }
                    else
                    {
                        var cartItem = new CartItem
                        {
                            CustomerId = customerId,
                            FurnitureId = comboItem.FurnitureId,
                            Quantity = comboItem.Quantity,
                            UnitPrice = comboItem.Furniture.Price - comboItem.ItemDiscountAmount,
                            CreatedAt = DateTime.Now
                        };
                        _context.CartItems.Add(cartItem);
                    }
                }

                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"All items from '{combo.Name}' combo added to cart successfully!";

                return RedirectToAction("Index", "Cart");
            }
            catch
            {
                // In production, log the exception
                TempData["ErrorMessage"] = "An error occurred while adding combo to cart. Please try again.";
                return RedirectToAction("Details", "Combo", new { id = comboId });
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateQuantity(int cartItemId, int quantity)
        {
            var customerId = GetCustomerId();
            var cartItem = await _context.CartItems
                .Include(ci => ci.Furniture)
                .FirstOrDefaultAsync(ci => ci.Id == cartItemId && ci.CustomerId == customerId);

            if (cartItem != null)
            {
                if (quantity <= 0)
                {
                    _context.CartItems.Remove(cartItem);
                }
                else if (quantity <= cartItem.Furniture.Stock)
                {
                    cartItem.Quantity = quantity;
                    _context.CartItems.Update(cartItem);
                }
                else
                {
                    TempData["ErrorMessage"] = "Insufficient stock available.";
                    return RedirectToAction("Index");
                }

                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Cart updated successfully!";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> RemoveFromCart(int cartItemId)
        {
            var customerId = GetCustomerId();
            var cartItem = await _context.CartItems
                .FirstOrDefaultAsync(ci => ci.Id == cartItemId && ci.CustomerId == customerId);

            if (cartItem != null)
            {
                _context.CartItems.Remove(cartItem);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Item removed from cart!";
            }

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> GetCartCount()
        {
            var customerId = GetCustomerId();
            var count = await _context.CartItems
                .Where(ci => ci.CustomerId == customerId)
                .SumAsync(ci => ci.Quantity);

            return Json(count);
        }

        private int GetCustomerId()
        {
            return int.Parse(User.FindFirst("CustomerId")?.Value ?? "0");
        }
    }
}
