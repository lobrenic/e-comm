using e_comm.Data;
using e_comm.Extensions;
using e_comm.Models;
using e_comm.Pricing;
using e_comm.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace e_comm.Controllers
{
    public class CartController : Controller
    {
        private readonly AppDbContext _context;
        private readonly CartPricingService _pricing;
        public CartController(AppDbContext context, CartPricingService pricing)
        {
            _context = context;
            _pricing = pricing;
        }

        public async Task<IActionResult> Index()
        {
            var cart = HttpContext.Session.GetCart();
            var couponCode = HttpContext.Session.GetString(CartKeys.Coupon);

            var pricing = await _pricing.PriceAsync(cart, couponCode, ShippingMethod.Standard);

            var viewModel = new CartViewModel
            {
                Cart = cart,
                Price = pricing.Price,
                CouponCode=couponCode
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int productId,int quantity = 1, string? returnUrl=null)
        {
            if (quantity < 1)
            {
                quantity = 1;
            }
            var product = await _context.Products
                 .FirstOrDefaultAsync(p => p.Id == productId);

            if (product == null)
            {
                return NotFound();
            }
            var cart = HttpContext.Session.GetCart();

            var inCart = cart.Items.FirstOrDefault(i => i.ProductId == productId)?.Quantity ?? 0;
            var available = product.Stock - inCart;
            if (available <= 0)
            {
                TempData["CartWarning"] =
                    $"No more units of \"{product.Name}\" available (in stock: {product.Stock}).";

                return RedirectBack(returnUrl);
            }
            if (quantity > available)
            {
                quantity = available;
                TempData["CartWarning"] =
                    $"Only {product.Stock} of \"{product.Name}\" in stock. Quantity was adjusted.";
            }
            else
            {
                TempData["CartSuccess"] = $"\"{product.Name}\" added to cart.";
            }
            cart.AddItem(product.Id, product.Name, product.Price, quantity);
            HttpContext.Session.SaveCart(cart);


            return RedirectBack(returnUrl);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int productId)
        {
            var cart=HttpContext.Session.GetCart();
            cart.RemoveItem(productId);
            HttpContext.Session.SaveCart(cart);

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateQuantity(int productId,int quantity)
        {
            var cart=HttpContext.Session.GetCart();

            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == productId);
            if (product == null)
            {
                cart.RemoveItem(productId);
                TempData["CartWarning"] = "A product in your cart is no longer available and was removed.";
            }
            else
            {
                if (quantity > product.Stock)
                {
                    quantity = product.Stock;
                    TempData["CartWarning"] =
                        $"Only {product.Stock} of \"{product.Name}\" in stock. Quantity was adjusted.";
                }
                cart.UpdateQuantity(productId, quantity);
            }
            HttpContext.Session.SaveCart(cart);

            return RedirectToAction(nameof(Index));
        }

        private IActionResult RedirectBack(string? returnUrl)
        {
            if(!string.IsNullOrEmpty(returnUrl)&& Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ApplyCoupon(string? code)
        {
            code = code?.Trim().ToUpperInvariant();

            if (string.IsNullOrEmpty(code))
                TempData["CartWarning"] = "Enter a coupon code.";
            else
                HttpContext.Session.SetString(CartKeys.Coupon, code);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveCoupon()
        {
            HttpContext.Session.Remove(CartKeys.Coupon);
            return RedirectToAction(nameof(Index));
        }
    }
}
