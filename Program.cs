using OnlineShopManagement.Models;
using OnlineShopManagement.Services;

namespace OnlineShopManagement
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Shop shop = new Shop();

            try
            {
                // Products
                Product p1 = new Product(1, "Laptop", 1500, 5);
                Product p2 = new Product(2, "Mouse", 50, 10);

                shop.AddProduct(p1);
                shop.AddProduct(p2);

                // Customer
                Customer customer =
                    new Customer(1, "John Smith");

                shop.RegisterCustomer(customer);

                // Order
                OnlineOrder order =
                    new OnlineOrder(
                        1001,
                        customer,
                        new List<Product> { p1, p2 },
                        "New York");

                shop.CreateOrder(order);

                // Process Order
                shop.ProcessNextOrder();

                // Show Orders
                shop.ShowCustomerOrders(1);

                // Best Sellers
                shop.ShowBestSellingProducts();

                // Income
                shop.CalculateTotalIncome();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}