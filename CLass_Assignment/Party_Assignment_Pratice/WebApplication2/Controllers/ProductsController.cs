using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    public class ProductsController : Controller
    {
        private readonly FoodDeliveryContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly IHttpContextAccessor _accessor;

        public ProductsController(FoodDeliveryContext context, IWebHostEnvironment env, IHttpContextAccessor accessor)
        {
            _context = context;
            _env = env;
            _accessor = accessor;
        }
       
       
        public IActionResult Index()
        {
           
        
            var products = _context.products
                                   .Include(p => p.categ)
                                   .ToList();

            return View(products);
        
        }

        public IActionResult fetchProducts(int cid)
        {
            var result = _context.products.Where(e => e.Categid == cid).Select(e => new
            {
                id = e.Id,
                text = e.Name
            }).ToList();
            return Json(result);
        }
        public IActionResult ProductToCartByCategory()
        {
            // Load categories for dropdown
            ViewBag.Categories = new SelectList(_context.categories, "Id", "Name");
            return View();
        }
        public IActionResult ProductsByCategory(int id)
        {
            var products = _context.products.Where(e => e.Categid == id).ToList();
                                   

            return View(products);
        }

    
        public IActionResult Create()
        {
            ViewBag.Categid = new SelectList(_context.categories, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product, IFormFile File)
        {
            if (ModelState.IsValid)
            {
                if (File != null && File.Length > 0)
                {
                    // Allow only image + pdf
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".pdf" };
                    var extension = Path.GetExtension(File.FileName).ToLower();

                    if (!allowedExtensions.Contains(extension))
                    {
                        ModelState.AddModelError("", "Only JPG, PNG and PDF files are allowed.");
                        ViewBag.Categid = new SelectList(_context.categories, "Id", "Name", product.Categid);
                        return View(product);
                    }

                    // Create folder inside wwwroot
                    var folder = Path.Combine(_env.WebRootPath, "product-files");

                    if (!Directory.Exists(folder))
                        Directory.CreateDirectory(folder);

                    // Generate unique filename
                    var fileName = Guid.NewGuid().ToString() + extension;
                    var filePath = Path.Combine(folder, fileName);

                    // Save file to folder
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await File.CopyToAsync(stream);
                    }

                    // Save relative path in database
                    product.FilePath = "/product-files/" + fileName;
                }

                _context.products.Add(product);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categid = new SelectList(_context.categories, "Id", "Name", product.Categid);
            return View(product);
        }

        public IActionResult Edit(int id)
        {
            var product = _context.products.Find(id);

            if (product == null)
                return NotFound();

            ViewBag.Categid = new SelectList(_context.categories, "Id", "Name", product.Categid);

            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Product product)
        {
            if (ModelState.IsValid)
            {
                _context.products.Update(product);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categid = new SelectList(_context.categories, "Id", "Name", product.Categid);
            return View(product);
        }

        public IActionResult Delete(int id)
        {
            var product = _context.products
                                  .Include(p => p.categ)
                                  .FirstOrDefault(p => p.Id == id);

            if (product == null)
                return NotFound();

            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(Product product)
        {
            var existingProduct = _context.products.Find(product.Id);

            if (existingProduct != null)
            {
                _context.products.Remove(existingProduct);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
