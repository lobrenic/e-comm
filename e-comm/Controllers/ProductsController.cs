using e_comm.Data;
using e_comm.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace e_comm.Controllers
{
    public class ProductsController:Controller
    {

        private readonly AppDbContext _context;

        public ProductsController(AppDbContext context)
        { 
            _context = context;
        }
        public async Task<IActionResult> Index(string? search, int? categoryId)
        {
            var query = _context.Products
                .Include(p => p.ProductCategories)
                .ThenInclude(pc => pc.Category).AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p => p.Name.Contains(search));

            }
            if (categoryId!=null)
            {
                query=query.Where(p=> p.ProductCategories.Any(pc=>pc.CategoryId==categoryId));
            }
            var viewModel = new ProductIndexViewModel
            {
                Products = await query.OrderBy(p => p.Name).ToListAsync(),
                Categories = await _context.Categories.OrderBy(c => c.Name).ToListAsync(),
                Search = search,
                CategoryId = categoryId
            };

            return View(viewModel);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if(id == null)
            {
                return NotFound();
            }
            var product=await _context.Products.Include(p => p.ProductCategories)
                .ThenInclude(pc => pc.Category).FirstOrDefaultAsync(p=>p.Id==id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }
    }
}
