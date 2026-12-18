using e_comm.Cart;
using e_comm.Data;
using e_comm.Extensions;
using e_comm.Models;
using e_comm.Pricing;
using e_comm.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace e_comm.Controllers
{
    [Authorize]
    public class CheckoutController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly CartPricingService _pricing;

        public CheckoutController(
            AppDbContext context,
            UserManager<ApplicationUser> userManager,
            CartPricingService pricing)
        {
            _context = context;
            _userManager = userManager;
            _pricing = pricing;
        }

        public async Task<IActionResult> Index(ShippingMethod shippingMethod = ShippingMethod.Standard)
        {
            var cart = HttpContext.Session.GetCart();

            if (!cart.Items.Any())
            {
                TempData["CartWarning"] = "Your cart is empty.";
                return RedirectToAction("Index", "Cart");
            }

            var couponCode = HttpContext.Session.GetString(CartKeys.Coupon);
            var pricing = await _pricing.PriceAsync(cart, couponCode, shippingMethod);

            var viewModel = new CheckoutViewModel
            {
                Cart = cart,
                Price = pricing.Price,
                ShippingMethod = shippingMethod
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Place(ShippingMethod shippingMethod)
        {
            var cart = HttpContext.Session.GetCart();

            if (!cart.Items.Any())
            {
                TempData["CartWarning"] = "Your cart is empty.";
                return RedirectToAction("Index", "Cart");
            }

            if (!Enum.IsDefined(shippingMethod))
            {
                shippingMethod = ShippingMethod.Standard;
            }

            var userId = _userManager.GetUserId(User);
            if (userId == null)
            {
                return Challenge();
            }

            var couponCode = HttpContext.Session.GetString(CartKeys.Coupon);
            var pricing = await _pricing.PriceAsync(cart, couponCode, shippingMethod);

            // Validate everything BEFORE changing anything.
            var problems = new List<string>();
            foreach (var item in cart.Items)
            {
                if (!pricing.Products.TryGetValue(item.ProductId, out var product))
                {
                    problems.Add($"\"{item.Name}\" is no longer available.");
                }
                else if (product.Stock < item.Quantity)
                {
                    problems.Add($"Only {product.Stock} of \"{product.Name}\" in stock.");
                }
            }

            if (problems.Any())
            {
                TempData["CartWarning"] = string.Join(" ", problems) + " Please adjust your cart.";
                return RedirectToAction("Index", "Cart");
            }

            var price = pricing.Price;

            var order = new Order(0, DateTime.UtcNow, OrderStatus.New, price.Total, userId)
            {
                Subtotal = price.Subtotal,
                DiscountAmount = price.DiscountAmount,
                CouponCode = price.CouponCode,
                ShippingMethod = shippingMethod,
                ShippingCost = price.ShippingCost
            };

            foreach (var item in cart.Items)
            {
                var product = pricing.Products[item.ProductId];

                order.Items.Add(new OrderItem(0, item.Quantity, product.Price, product.Id, 0));
                product.Stock -= item.Quantity;
            }

            if (pricing.Coupon != null && price.CouponCode != null)
            {
                pricing.Coupon.TimesUsed++;
            }

            _context.Orders.Add(order);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                TempData["CartWarning"] =
                    "Stock or coupon changed while you were ordering. Please review your cart and try again.";
                return RedirectToAction("Index", "Cart");
            }

            HttpContext.Session.SaveCart(new ShoppingCart());
            HttpContext.Session.Remove(CartKeys.Coupon);

            TempData["CartSuccess"] = $"Order #{order.Id} placed. Thank you!";
            return RedirectToAction("Details", "Orders", new { id = order.Id });
        }
    }
}