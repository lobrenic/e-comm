using e_comm.Data;
using e_comm.Models;
using e_comm.Rules;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace e_comm.Controllers
{
    [Authorize(Roles =IdentitySeeder.AdminRole)]
    public class AdminOrdersController : Controller
    {
        private readonly AppDbContext _context;

        public AdminOrdersController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult>Index()
        {
            var orders=await _context.Orders
                .Include(o=>o.User).Include(o=>o.Items)
                .OrderByDescending(o=>o.CreatedAt)
                .ToListAsync();
            return View(orders);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(int id, OrderStatus newStatus)
        {
            var order= await _context.Orders.FirstOrDefaultAsync(o=> o.Id == id);

            if (order == null)
                return NotFound();

            if(!OrderStatusRules.CanTransition(order.Status, newStatus))
            {
                TempData["CartWarning"] = $"Order #{order.Id} cannot move from {order.Status} to {newStatus}.";
                return RedirectToAction(nameof(Index));
            }

            order.Status = newStatus;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                TempData["CartWarning"] = "The order was changed in the meantime. Please try again.";
                return RedirectToAction(nameof(Index));
            }

            TempData["CartSuccess"] = $"Order #{order.Id} is now {newStatus}.";
            return RedirectToAction(nameof(Index));
        }
    }
}
