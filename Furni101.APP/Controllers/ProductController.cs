using Furni101.APP.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Furni101.APP.Controllers
{
    public class ProductController : Controller
    {
       private readonly FurniDbContext _context;

            public ProductController(FurniDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {

           var products=_context.Products.ToList();
            ViewBag.Products=products;
           
            return View(await _context.Products.AsQueryable().ToListAsync());
        }
    
    }
}
