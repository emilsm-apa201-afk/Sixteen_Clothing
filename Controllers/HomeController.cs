using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sixteen_Clothing.DAL;
using Sixteen_Clothing.Models;
using Sixteen_Clothing.ViewModels;

namespace Sixteen_Clothing.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _context;


        public HomeController(
            ILogger<HomeController> logger,
            AppDbContext context)
        {
            _logger = logger;
            _context = context;
        }
        
        public async Task<IActionResult> Index()
        {
            HomeVM vm = new HomeVM()
            {
                Products = await _context.Products.ToListAsync()
            };
            return View(vm);
        }
       
    }
}
