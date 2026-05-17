namespace OnlineShopManagement.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public int SoldCount { get; set; }

        public Product(int productId, string name, decimal price, int stock)
        {
            ProductId = productId;
            Name = name;
            Price = price;
            Stock = stock;
            SoldCount = 0;
        }

        public override string ToString()
        {
            return $"{ProductId} - {Name} | Price: {Price} | Stock: {Stock}";
        }
    }
}