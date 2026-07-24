using System.ComponentModel.DataAnnotations;

namespace EREticarett.Data.Entities
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [EmailAddress]
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Email { get; set; }
        [Required]
        public string PasswordHash { get; set; }
        public string Role { get; set; } // Rol bilgisi ekleyin (örneğin: "Admin", "User")

    }
}
