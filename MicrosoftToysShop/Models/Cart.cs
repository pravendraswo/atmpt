namespace MicrosoftToysShop.Models
{
    public class Cart
    {
        public List<CartItem> Items { get; set; } = new List<CartItem>();
        public decimal TotalAmount => Items.Sum(item => item.Total);
        public int TotalItems => Items.Sum(item => item.Quantity);
    }
}