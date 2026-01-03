using Microsoft.AspNetCore.Mvc;

namespace Sixteen_Clothing.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
