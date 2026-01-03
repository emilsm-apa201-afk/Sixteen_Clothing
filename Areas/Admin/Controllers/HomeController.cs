using Microsoft.AspNetCore.Mvc;

namespace Sixteen_Clothing.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class HomeController : Controller
    {     
        public IActionResult Index()
        {
            return View();
        }
    }
}
