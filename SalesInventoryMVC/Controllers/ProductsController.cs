using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalesInventoryMVC.Models;

namespace SalesInventoryMVC.Controllers
{
    [Authorize]
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _context.Products.Include(p => p.ProductImages).ToListAsync();
            return View(products);
        }

        public IActionResult Create()
        {
            ViewBag.Categories = _context.Categories.ToList();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Product product, IFormFile[] images)
        {
            if (ModelState.IsValid)
            {
                _context.Add(product);
                await _context.SaveChangesAsync();

                if (images != null)
                {
                    foreach (var image in images)
                    {
                        using var memoryStream = new MemoryStream();
                        await image.CopyToAsync(memoryStream);
                        var productImage = new ProductImage
                        {
                            ProductID = product.PID,
                            Photo = memoryStream.ToArray()
                        };
                        _context.Add(productImage);
                    }
                    await _context.SaveChangesAsync();
                }

                // Log
                _context.Logs.Add(new Log { UserID = User.Identity.Name, Date = DateTime.Now, Operation = $"Added product {product.ProductName}" });
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            ViewBag.Categories = _context.Categories.ToList();
            return View(product);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var product = await _context.Products.Include(p => p.ProductImages).FirstOrDefaultAsync(p => p.PID == id);
            if (product == null)
            {
                return NotFound();
            }
            ViewBag.Categories = _context.Categories.ToList();
            return View(product);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Product product, IFormFile[] images)
        {
            if (id != product.PID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(product);
                    await _context.SaveChangesAsync();

                    if (images != null)
                    {
                        // Remove old images
                        var oldImages = _context.ProductImages.Where(pi => pi.ProductID == id);
                        _context.RemoveRange(oldImages);

                        foreach (var image in images)
                        {
                            using var memoryStream = new MemoryStream();
                            await image.CopyToAsync(memoryStream);
                            var productImage = new ProductImage
                            {
                                ProductID = product.PID,
                                Photo = memoryStream.ToArray()
                            };
                            _context.Add(productImage);
                        }
                        await _context.SaveChangesAsync();
                    }

                    // Log
                    _context.Logs.Add(new Log { UserID = User.Identity.Name, Date = DateTime.Now, Operation = $"Updated product {product.ProductName}" });
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductExists(product.PID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Categories = _context.Categories.ToList();
            return View(product);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
            _context.Products.Remove(product);

            var images = _context.ProductImages.Where(pi => pi.ProductID == id);
            _context.RemoveRange(images);

            await _context.SaveChangesAsync();

            // Log
            _context.Logs.Add(new Log { UserID = User.Identity.Name, Date = DateTime.Now, Operation = $"Deleted product {product.ProductName}" });
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.PID == id);
        }
    }
}