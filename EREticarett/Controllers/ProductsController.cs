using EREticarett.Data;
using EREticarett.Data.Entities;
using EREticarett.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;

namespace EREticarett.Controllers
{
    public class ProductsController : Controller
    {

        private readonly ILogger<ProductsController> _logger;
        private readonly ApplicationDbContext _context;
        public ProductsController(ILogger<ProductsController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }


        public IActionResult Index()
        {
            var products = _context.urunler
                .Where(p => p.Stock > 0) // Only include products with stock
                .Select(p => new ProductDetail
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    ImageUrl = p.ImageUrl
                })
                .ToList();

            return View(products);
        }
        [Route("Details")]
        public IActionResult Details(int id)
        {
            var product = _context.urunler
                .Where(p => p.Id == id)
                .Select(p => new ProductDetail
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    ImageUrl = p.ImageUrl,
                    // Add other fields as needed
                })
                .FirstOrDefault();

            if (product == null)
                return NotFound();

            return View(product);
        }
        public IActionResult Products()
        {
            var products = _context.urunler.ToList();
            return View(products);
        }

        public IActionResult Category(string name)
        {
            // Kategori adı ile eşleşen kategoriyi bul
            var category = _context.categories.FirstOrDefault(c => c.Name == name);
            if (category == null)
                return NotFound("Kategori bulunamadı.");

            // O kategoriye ait TÜM ürünleri getir
            var products = _context.urunler
                .Where(p => p.CategoryId == category.Id)
                .ToList();

            return View(products); // Views/Products/Category.cshtml
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int quantity)
        {
            var product = await _context.urunler.FindAsync(productId);

            if (product == null)
            {
                return NotFound("Ürün bulunamadı.");
            }

            var cart = GetCart();
            var cartItem = cart.FirstOrDefault(i => i.Id == productId);

            // Sepetteki mevcut miktar ile eklenmek istenen miktarın toplamını al
            var totalQuantity = (cartItem?.Quantity ?? 0) + quantity;

            // Stok kontrolü
            if (product.Stock < totalQuantity)
            {
                TempData["StockError"] = $"'{product.Name}' için stokta yeterli ürün yok. En fazla {product.Stock} adet ekleyebilirsiniz.";
                return Redirect(Request.Headers["Referer"].ToString());
            }

            if (cartItem != null)
            {
                cartItem.Quantity += quantity;
            }
            else
            {
                cart.Add(new CartItemModel
                {
                    Id = product.Id,
                    Name = product.Name,
                    Quantity = quantity,
                    Price = product.Price,
                    Description = product.Description
                });
            }

            // Stoktan düşme işlemi
            product.Stock -= quantity;
            _context.Update(product);
            await _context.SaveChangesAsync();

            SaveCart(cart);

            return RedirectToAction("Cart");
        }

        public IActionResult Cart()
        {
            var cart = GetCart();
            ViewBag.TotalPrice = cart.Sum(item => item.Price * item.Quantity);
            return View(cart);
        }

        private List<CartItemModel> GetCart()
        {
            var cartJson = HttpContext.Session.GetString("Cart");
            if (string.IsNullOrEmpty(cartJson))
            {
                return new List<CartItemModel>();
            }
            return JsonConvert.DeserializeObject<List<CartItemModel>>(cartJson);
        }

        private void SaveCart(List<CartItemModel> cart)
        {
            var cartJson = JsonConvert.SerializeObject(cart);
            HttpContext.Session.SetString("Cart", cartJson);
        }
     }
    }



