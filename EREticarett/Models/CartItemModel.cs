namespace EREticarett.Models
{
    public class CartItemModel
    {
        public int Id { get; set; } // Unique identifier for the product
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string Description { get; set; }
    }
}