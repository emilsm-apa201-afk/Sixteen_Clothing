using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sixteen_Clothing.DAL;
using Sixteen_Clothing.Models;

namespace Sixteen_Clothing.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {
        public readonly AppDbContext _context;
        public ProductController(AppDbContext context)
        {
            _context = context;
        }
        public async Task<ActionResult> Index()
        {
            List<Product> products = await _context.Products.ToListAsync();

            return View(products);
        }


        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Product product)
        {
            if (!ModelState.IsValid)
            {
                return View(product);
            }

            if (product.Photo == null)
            {
                ModelState.AddModelError("Photo", "Şəkil seçilməlidir");
                return View(product);
            }

            if (!product.Photo.ContentType.Contains("image/"))
            {
                ModelState.AddModelError("Photo", "Yalnız şəkil faylı");
                return View(product);
            }

            if (product.Photo.Length > 2 * 1024 * 1024)
            {
                ModelState.AddModelError("Photo", "Max 2MB");
                return View(product);
            }

            string fileName = Guid.NewGuid() + "_" + product.Photo.FileName;

            string path = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot/assets/images",
                fileName
            );

            using (FileStream stream = new(path, FileMode.Create))
            {
                await product.Photo.CopyToAsync(stream);
            }

            product.Image = fileName;

            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


        public async Task<ActionResult> Update(int? id)
        {
            if (id == null || id < 1)
            {
                return BadRequest();
            }

            Product product = await _context.Products.FirstOrDefaultAsync(c => c.Id == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        [HttpPost]

        public async Task<ActionResult> Update(int? id, Product product)
        {
            if (id == null || id < 1)
            {
                return BadRequest();
            }

            Product exists = await _context.Products.FirstOrDefaultAsync(c => c.Id == id);
            if (exists == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View();
            }

            bool result = await _context.Products.AnyAsync(c => c.Name == product.Name);
            if (result)
            {
                ModelState.AddModelError("Name", "Bu Product sistemde var");
                return View();
            }

            exists.Name = product.Name;
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        public async Task<ActionResult> Delete(int id)
        {
            if (id == null || id < 1)
            {
                return BadRequest();
            }

            Product product = await _context.Products.FirstOrDefaultAsync(c => c.Id == id);
            if (product == null)
            {
                return NotFound();
            }

            if (!product.IsDeleted)
            {
                product.IsDeleted = true;
            }
            else
            {
                _context.Products.Remove(product);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Detail(int? id)
        {
            Product? product = await _context.Products.FirstOrDefaultAsync(c => c.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }
    }
}
