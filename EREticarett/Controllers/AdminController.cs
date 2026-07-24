using EREticarett.Data;
using EREticarett.Data.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace EREticarett.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;


        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/Products
        public async Task<IActionResult> Products()
        {
            var products = await _context.urunler.Include(p => p.Category).ToListAsync();
            return View(products);
        }

        // GET: Admin/EditProduct/5
        public async Task<IActionResult> EditProduct(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.urunler.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            // Kategorileri veritabanýndan çekip ViewBag'e atýyoruz.
            ViewBag.Categories = await _context.categories.ToListAsync();
            return View(product);
        }

        // POST: Admin/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProduct(int id, [Bind("Id,Name,Description,Price,Stock,ImageUrl,CategoryId")] Product product)
        {
            if (id != product.Id)
            {
                return NotFound();
            }

            // Category nesnesinden kaynaklanabilecek validasyon hatalarýný temizle
            ModelState.Remove("Category");

            if (ModelState.IsValid)
            {
                try
                {
                    // Mevcut ürünü veritabanýndan bul ve sadece formdan gelen alanlarý güncelle
                    var productToUpdate = await _context.urunler.FindAsync(id);
                    if (productToUpdate == null)
                    {
                        return NotFound();
                    }

                    productToUpdate.Name = product.Name;
                    productToUpdate.Description = product.Description;
                    productToUpdate.Price = product.Price;
                    productToUpdate.Stock = product.Stock;
                    productToUpdate.ImageUrl = product.ImageUrl;
                    productToUpdate.CategoryId = product.CategoryId;

                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductExists(product.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Products));
            }

            // ModelState geçersizse, formu tekrar göstermeden önce Kategori listesini ViewBag'e ekle
            ViewBag.Categories = await _context.categories.ToListAsync();
            return View(product);
        }

        private bool ProductExists(int id)
        {
            return _context.urunler.Any(e => e.Id == id);
        }
    }
}