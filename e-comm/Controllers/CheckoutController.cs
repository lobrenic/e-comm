using e_comm.Data;
using e_comm.Extensions;
using e_comm.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration.UserSecrets;

namespace e_comm.Controllers
{
    [Authorize]
    public class CheckoutController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CheckoutController(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            var cart = HttpContext.Session.GetCart();
            if (!cart.Items.Any())
            {
                TempData["CartWarning"] = "Your cart is empty.";
                return RedirectToAction("Index", "Cart");
            }
            return View(cart);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Place()
        {
            var cart=HttpContext.Session.GetCart();
            if (!cart.Items.Any())
            {
                TempData["CartWarning"] = "Your cart is empty";
                return RedirectToAction("Index", "Cart");
            }

            var userId = _userManager.GetUserId(User);
            if (userId == null)
            {
                return Challenge();
            }

            var productIds=cart.Items.Select(i=>i.ProductId).ToList();
            var products=await _context.Products
                .Where(p=>productIds.Contains(p.Id))
                .ToDictionaryAsync(p=>p.Id);

            var problems = new List<string>();
            foreach(var item in cart.Items)
            {
                if(!products.TryGetValue(item.ProductId,out var product))
                {
                    problems.Add($"\"{item.Name}\" is no longer available.");
                }else if (product.Stock < item.Quantity)
                {
                    problems.Add($"Only {product.Stock} of \"{product.Name}\" in stock.");
                }
            }
            if (problems.Any())
            {
                TempData["CartWarning"] = string.Join(" ", problems) + " Please adjust your cart.";
                return RedirectToAction("Index", "Cart");
            }
            var order = new Order(0, DateTime.UtcNow, "New", 0m, userId);
            decimal total = 0;

            foreach(var item in cart.Items)
            {
                var product = products[item.ProductId];

                order.Items.Add(new OrderItem(0,item.Quantity,product.Price,product.Id,0));
                product.Stock -= item.Quantity;
                total += product.Price * item.Quantity;
            }

            order.Total = total;
            _context.Orders.Add(order);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                TempData["CartWarning"] =
                    "Stock changed while you were ordering. Please review your cart and try again.";
                return RedirectToAction("Index", "Cart");
            }

            HttpContext.Session.Remove(e_comm.Extensions.SessionExtensions.CartKey);
            TempData["CartSuccess"] = $"Order #{order.Id} placed. Thank you!";
            return RedirectToAction("Details", "Orders", new { id = order.Id });
        }
    }
}
