using Microsoft.AspNetCore.Mvc;

namespace EREticarett.Controllers
{
    public class PolicyController : Controller
    {
        public IActionResult Privacy()
        {
            ViewData["Title"] = "Gizlilik Politikası";
            return View();
        }

        public IActionResult Kvkk()
        {
            ViewData["Title"] = "KVKK Aydınlatma Metni";
            return View();
        }

        public IActionResult Cookies()
        {
            ViewData["Title"] = "Çerez Politikası";
            return View();
        }

        public IActionResult DistanceSales()
        {
            ViewData["Title"] = "Mesafeli Satış Sözleşmesi";
            return View();
        }

        public IActionResult PreInformation()
        {
            ViewData["Title"] = "Ön Bilgilendirme Formu";
            return View();
        }
    }
}