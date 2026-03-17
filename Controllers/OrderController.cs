using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using FurnitureOrderingSystemCustomer.Data;
using FurnitureOrderingSystemCustomer.Models;
using System.Security.Claims;

namespace FurnitureOrderingSystemCustomer.Controller
{
    [Authorize]
    public class OrderController : Microsoft.AspNetCore.Mvc.Controller
    {
        private readonly ApplicationDbContext _context;

        public OrderController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Display all orders for the logged-in customer
        public async Task<IActionResult> Index()
        {
            var customerId = GetCustomerId();
            var orders = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Furniture)
                .Where(o => o.CustomerId == customerId)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View(orders);
        }

        // Display order details
        public async Task<IActionResult> Details(int id)
        {
            var customerId = GetCustomerId();
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Furniture)
                .ThenInclude(f => f.Category)
                .Include(o => o.Customer)
                .FirstOrDefaultAsync(o => o.Id == id && o.CustomerId == customerId);

            if (order == null)
            {
                TempData["ErrorMessage"] = "Order not found.";
                return RedirectToAction("Index");
            }

            return View(order);
        }

        // Show checkout page
        public async Task<IActionResult> Checkout()
        {
            var customerId = GetCustomerId();
            var cartItems = await _context.CartItems
                .Include(ci => ci.Furniture)
                .ThenInclude(f => f.Category)
                .Where(ci => ci.CustomerId == customerId)
                .ToListAsync();

            if (!cartItems.Any())
            {
                TempData["ErrorMessage"] = "Your cart is empty. Add some items before checkout.";
                return RedirectToAction("Index", "Cart");
            }

            // Get customer details for pre-filling the form
            var customer = await _context.Customers.FindAsync(customerId);

            var checkoutViewModel = new CheckoutViewModel
            {
                CartItems = cartItems,
                Customer = customer,
                DeliveryAddress = customer?.Address ?? "",
                DeliveryCity = customer?.City ?? "",
                DeliveryPostalCode = customer?.PostalCode ?? "",
                ContactPhone = customer?.Phone ?? "",
                TotalAmount = cartItems.Sum(ci => ci.Quantity * ci.Furniture.Price)
            };

            return View(checkoutViewModel);
        }

        // Process the order
        [HttpPost]
        public async Task<IActionResult> PlaceOrder(CheckoutViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var customerId = GetCustomerId();
                var cartItems = await _context.CartItems
                    .Include(ci => ci.Furniture)
                    .ThenInclude(f => f.Category)
                    .Where(ci => ci.CustomerId == customerId)
                    .ToListAsync();

                model.CartItems = cartItems;
                model.TotalAmount = cartItems.Sum(ci => ci.Quantity * ci.Furniture.Price);
                return View("Checkout", model);
            }

            try
            {
                var customerId = GetCustomerId();
                var cartItems = await _context.CartItems
                    .Include(ci => ci.Furniture)
                    .Where(ci => ci.CustomerId == customerId)
                    .ToListAsync();

                if (!cartItems.Any())
                {
                    TempData["ErrorMessage"] = "Your cart is empty.";
                    return RedirectToAction("Index", "Cart");
                }

                // Check stock availability
                foreach (var cartItem in cartItems)
                {
                    if (cartItem.Furniture.Stock < cartItem.Quantity)
                    {
                        TempData["ErrorMessage"] = $"Insufficient stock for {cartItem.Furniture.Name}. Available: {cartItem.Furniture.Stock}";
                        return RedirectToAction("Checkout");
                    }
                }

                // Calculate Total Amount first
                decimal subtotal = cartItems.Sum(ci => ci.Quantity * ci.Furniture.Price);
                decimal discountAmount = 0;
                string? appliedCouponCode = null;

                // Validate and apply coupon if provided
                if (!string.IsNullOrEmpty(model.CouponCode))
                {
                    var currentDate = DateTime.Now;
                    var coupon = await _context.Coupons
                        .FirstOrDefaultAsync(c => c.Code == model.CouponCode && c.IsActive && 
                                                  c.StartDate <= currentDate && 
                                                  c.ExpiryDate > currentDate);

                    if (coupon != null)
                    {
                        // Check usage limit
                        if (coupon.UsageLimit == 0 || coupon.UsedCount < coupon.UsageLimit)
                        {
                            // Check min order amount
                            if (subtotal >= coupon.MinOrderAmount)
                            {
                                // Calculate discount
                                if (coupon.DiscountType == "Percentage")
                                {
                                    discountAmount = (subtotal * coupon.DiscountValue) / 100;
                                    if (coupon.MaxDiscount.HasValue && discountAmount > coupon.MaxDiscount.Value)
                                    {
                                        discountAmount = coupon.MaxDiscount.Value;
                                    }
                                }
                                else
                                {
                                    discountAmount = coupon.DiscountValue;
                                }

                                appliedCouponCode = model.CouponCode;
                                
                                // Increment used count
                                coupon.UsedCount++;
                                _context.Coupons.Update(coupon);
                            }
                        }
                    }
                }

                // Create order
                var order = new Order
                {
                    OrderNumber = GenerateOrderNumber(),
                    CustomerId = customerId,
                    OrderDate = DateTime.Now,
                    TotalAmount = subtotal - discountAmount,
                    DiscountAmount = discountAmount,
                    CouponCode = appliedCouponCode,
                    Status = "Pending",
                    DeliveryAddress = model.DeliveryAddress,
                    DeliveryCity = model.DeliveryCity,
                    DeliveryPostalCode = model.DeliveryPostalCode,
                    ContactPhone = model.ContactPhone,
                    Notes = model.Notes
                };

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                // Create order items and update stock
                foreach (var cartItem in cartItems)
                {
                    var orderItem = new OrderItem
                    {
                        OrderId = order.Id,
                        FurnitureId = cartItem.FurnitureId,
                        Quantity = cartItem.Quantity,
                        UnitPrice = cartItem.Furniture.Price,
                        TotalPrice = cartItem.Quantity * cartItem.Furniture.Price
                    };

                    _context.OrderItems.Add(orderItem);

                    // Update furniture stock
                    cartItem.Furniture.Stock -= cartItem.Quantity;
                    _context.Furnitures.Update(cartItem.Furniture);
                }

                // Clear cart
                _context.CartItems.RemoveRange(cartItems);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Order placed successfully! Order Number: {order.OrderNumber}";
                return RedirectToAction("Details", new { id = order.Id });
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "An error occurred while placing your order. Please try again.";
                return RedirectToAction("Checkout");
            }
        }

        // Cancel order (only if status is Pending)
        [HttpPost]
        public async Task<IActionResult> CancelOrder(int id)
        {
            var customerId = GetCustomerId();
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Furniture)
                .FirstOrDefaultAsync(o => o.Id == id && o.CustomerId == customerId);

            if (order == null)
            {
                TempData["ErrorMessage"] = "Order not found.";
                return RedirectToAction("Index");
            }

            if (order.Status != "Pending")
            {
                TempData["ErrorMessage"] = "Only pending orders can be cancelled.";
                return RedirectToAction("Details", new { id });
            }

            // Restore stock
            foreach (var orderItem in order.OrderItems)
            {
                orderItem.Furniture.Stock += orderItem.Quantity;
                _context.Furnitures.Update(orderItem.Furniture);
            }

            // Update order status
            order.Status = "Cancelled";
            _context.Orders.Update(order);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Order cancelled successfully. Stock has been restored.";
            return RedirectToAction("Details", new { id });
        }

        private int GetCustomerId()
        {
            return int.Parse(User.FindFirst("CustomerId")?.Value ?? "0");
        }

        private string GenerateOrderNumber()
        {
            return $"ORD-{DateTime.Now:yyyyMMdd}-{DateTime.Now.Ticks.ToString().Substring(10)}";
        }
    }
}
