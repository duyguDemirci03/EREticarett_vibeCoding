using System.ComponentModel.DataAnnotations;

namespace EREticarett.Models
{

    //AccountController login için de Register için de bu modeli kullanacak
    public class AccountViewModel
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public bool RememberMe { get; set; }
        public string? ReturnUrl { get; set; }  
        //login sonrası anasayfaya dönmek için 
    }


    public class RegisterViewModel
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }

        [Required, Compare(nameof(Password), ErrorMessage = "Şifreler eşleşmiyor")]
        public string ConfirmPassword { get; set; }
        public string? ReturnUrl { get; set; }
        // Register sonrası anasayfaya dönmek için 
        public bool KvkkApproved { get; set; }
        public bool TermsApproved { get; set; }
        public bool MarketingConsent { get; set; }

    }

}
