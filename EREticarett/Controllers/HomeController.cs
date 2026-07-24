using EREticarett.Data;
using EREticarett.Data.Entities;
using EREticarett.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace EREticarett.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public List<string> categoryNames { get; set; }
        public List<Product> Products { get; set; }
        // ýndex.cshtml in kullanacaðý ürün listesini PageModel üzerinden taþýdýk
        // property tipi entity class ismiyle(Product) birebir ayný olmalý 

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }



        public IActionResult Index()
        {
            Products = _context.urunler
                          .OrderByDescending(p => p.Id)
                          .ToList();
            ViewBag.CategoryNames = _context.categories
                                .Select(c => c.Name)
                                .Distinct()
                                .ToList();
            return View(Products);


        }



        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            ErrorViewModel errorViewModel = new();
            
                errorViewModel.Error = HttpContext.Session.GetString("ErrorMessage");
            
            return View(errorViewModel);
        }
    }
}
