using e_comm.Data;
using e_comm.Models;
using e_comm.Rules;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace e_comm.Controllers
{
    [Authorize]
    public class OrdersController : Controller
    {

        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public OrdersController(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var orders = await _context.Orders
                .Include(o => o.Items)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
            return View(orders);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();
            var userId = _userManager.GetUserId(User);
            var order=await _context.Orders
                .Include(o => o.Items)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);

            if (order == null)
            {
                return NotFound();
            }
            return View(order);
        }
        [HttpPost]
        [ValidateAntiForgeryTokenAttribute]
        public async Task<IActionResult> Pay (int id)
        {
            var userId=_userManager.GetUserId(User);
            var order = await _context.Orders
                .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);
            if (order == null)
                return NotFound();
            if (!OrderStatusRules.CanTransition(order.Status, OrderStatus.Paid))
            {
                TempData["CartWarnings"]=
                    $"Order #{order.Id} cannot be paid in status {order.Status}.";
                return RedirectToAction(nameof(Details), new { id });
            }

            order.Status = OrderStatus.Paid;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                TempData["CartWarning"] = "The order was changed in the meantime. Please try again.";
                return RedirectToAction(nameof(Details), new { id });
            }
            TempData["CartSuccess"] = $"Order #{order.Id} paid (simulated).";
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var userId=_userManager.GetUserId(User);
            var order = await _context.Orders.Include(o => o.Items)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);

            if (order == null)
                return NotFound();
            if (!OrderStatusRules.CanTransition(order.Status, OrderStatus.Cancelled))
            {
                TempData["CartWarning"]= $"Order #{order.Id} cannot be cancelled in status {order.Status}.";
                return RedirectToAction(nameof(Details), new { id });
            }

            foreach(var item in order.Items)
            {
                if (item.Product != null)
                    item.Product.Stock += item.Quantity;
            }

            order.Status = OrderStatus.Cancelled;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                TempData["CartWarning"] = "The order was changed in the meantime. Please try again.";
                return RedirectToAction(nameof(Details), new { id });
            }
            TempData["CartSuccess"] = $"Order #{order.Id} cancelled and stock restored.";
            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
