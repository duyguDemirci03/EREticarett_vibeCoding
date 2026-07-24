using EREticarett.Data;
using EREticarett.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace EREticarett.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int quantity)
        {
            var product = await _context.urunler.FindAsync(productId);
            if (product == null)
            {
                return Json(new { success = false, message = "Ürün bulunamadı." });
            }

            var cart = GetCart();
            var cartItem = cart.FirstOrDefault(i => i.Id == productId);

            var totalQuantityInCart = (cartItem?.Quantity ?? 0) + quantity;

            if (product.Stock < totalQuantityInCart)
            {
                return Json(new { success = false, message = $"'{product.Name}' için stokta yeterli ürün yok. En fazla {product.Stock} adet ekleyebilirsiniz." });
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

            return Json(new { success = true, message = "Ürün sepete eklendi!", cartCount = cart.Sum(item => item.Quantity) });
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