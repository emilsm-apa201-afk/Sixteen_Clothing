using Microsoft.AspNetCore.Mvc;

namespace Sixteen_Clothing.Controllers
{
    public class AboutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
