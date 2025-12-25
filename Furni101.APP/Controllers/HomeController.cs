using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Furni101.APP.Contexts; 
using Furni101.APP.Models;
using System.Linq;

namespace Furni101.APP.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly FurniDbContext _context;

        public HomeController(
            ILogger<HomeController> logger,
            FurniDbContext context) 
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
        
            var products = _context.Products.ToList();
            return View(products);
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}
