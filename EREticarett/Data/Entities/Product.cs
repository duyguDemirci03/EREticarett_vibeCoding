using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EREticarett.Data.Entities
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ürün adı zorunludur.")]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [Required(ErrorMessage = "Fiyat zorunludur.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
        public int Stock { get; set; }

        [NotMapped]
        public bool IsInStock => Stock > 0;

        [StringLength(255)]
        public string? ImageUrl { get; set; }

        public int CategoryId {  get; set; }
        public Category Category { get; set; } //cuma eklendi her bir ürünün bir kategorisi olduğu için
    }
}
