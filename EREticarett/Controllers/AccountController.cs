using EREticarett.Data;
using EREticarett.Data.Entities;
using EREticarett.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;

namespace EREticarett.Controllers
{
    public class AccountController : Controller
    {
        private readonly PasswordHasher<User> _passwordHasher = new PasswordHasher<User>();
        private readonly ILogger<AccountController> _logger;
        private readonly ApplicationDbContext _context;
        public AccountController(ILogger<AccountController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }


        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Index(AccountViewModel model)
        {
            return View();
        }

        public IActionResult Login()
        {
            return View("Login");
        }

        [HttpPost]
        public IActionResult Login(AccountViewModel model)
        {
            User user = _context.users.FirstOrDefault(z => z.Email == model.Email);

            if (user != null)
            {
                var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, model.Password);

                if (result == PasswordVerificationResult.Success ||
                    result == PasswordVerificationResult.SuccessRehashNeeded)
                {
                    HttpContext.Session.SetInt32("UserId", user.Id);
                    HttpContext.Session.SetString("UserName", user.Name);
                    HttpContext.Session.SetString("UserRole", user.Role); // Rol bilgisini session'a ekle
                    return RedirectHomePage();
                }
            }

            ModelState.AddModelError(string.Empty, "Geçersiz kullanıcı adı veya şifre.");
            return View(model);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Remove("UserId");
            return RedirectHomePage();
        }

        //hesabın yoksa üye ola tıkladıktan sonra Register viewını getirmek için
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(x => x.Value.Errors.Count > 0)
                    .Select(x => new
                    {
                        Field = x.Key,
                        Errors = x.Value.Errors.Select(e => e.ErrorMessage).ToList()
                    })
                    .ToList();

                foreach (var item in errors)
                {
                    Console.WriteLine($"FIELD: {item.Field}");
                    foreach (var err in item.Errors)
                    {
                        Console.WriteLine($"ERROR: {err}");
                    }
                }

                return View(model);
            }

            if (model.Password != model.ConfirmPassword)
            {
                ModelState.AddModelError("ConfirmPassword", "Şifreler eşleşmiyor.");
                return View(model);
            }

            User user = _context.users.FirstOrDefault(a => a.Email == model.Email);
            if (user != null)
            {
                HttpContext.Session.SetString("ErrorMessage", "Girmiş olduğunuz mail adresi sistemde tanımlıdır.Lütfen başka bir mail adresiyle kayıtolun");
                return RedirectErrorPage();
            }

            User newUser = new User();
            newUser.Name = model.Name;
            newUser.Surname = model.Surname;
            newUser.Email = model.Email;
            newUser.PasswordHash = _passwordHasher.HashPassword(newUser, model.Password);
            newUser.Role="User";

            _context.users.Add(newUser);
            _context.SaveChanges();

            HttpContext.Session.SetInt32("UserId", newUser.Id);
            HttpContext.Session.SetString("UserName", newUser.Name);

            return RedirectHomePage();
        }


        private IActionResult RedirectHomePage()
        {
            return RedirectToAction("Index", "Home");
        }


        private IActionResult RedirectErrorPage()
        {
            return RedirectToAction("Error", "Home");
        }



        [HttpPost]
        public IActionResult ÇıkışYap()
        {
            HttpContext.Session.Clear();               
            return RedirectToAction("Index", "Home");  
        }

    }
}

    

