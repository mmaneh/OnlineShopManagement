using OnlineShopManagement.Models;
using OnlineShopManagement.Exceptions;

namespace OnlineShopManagement.Services
{
    public class Shop
    {
        public Dictionary<int, Product> Products { get; set; }
        public Queue<Order> PendingOrders { get; set; }
        public Stack<Order> CancelledOrders { get; set; }
        public List<Customer> Customers { get; set; }

        public decimal TotalIncome { get; set; }

        public Shop()
        {
            Products = new Dictionary<int, Product>();
            PendingOrders = new Queue<Order>();
            CancelledOrders = new Stack<Order>();
            Customers = new List<Customer>();

            TotalIncome = 0;
        }

        public void AddProduct(Product product)
        {
            Products[product.ProductId] = product;
        }

        public void RegisterCustomer(Customer customer)
        {
            Customers.Add(customer);
        }

        public void CreateOrder(Order order)
        {
            foreach (var product in order.Products)
            {
                if (!Products.ContainsKey(product.ProductId))
                {
                    throw new ProductNotFoundException(
                        $"Product with ID {product.ProductId} not found.");
                }

                if (Products[product.ProductId].Stock <= 0)
                {
                    throw new OutOfStockException(
                        $"{product.Name} is out of stock.");
                }

                Products[product.ProductId].Stock--;
            }

            order.Customer.Orders.Add(order);

            PendingOrders.Enqueue(order);

            Console.WriteLine("Order created successfully.");
        }

        public void ProcessNextOrder()
        {
            if (PendingOrders.Count == 0)
            {
                throw new EmptyOrderQueueException(
                    "No pending orders.");
            }

            Order order = PendingOrders.Dequeue();

            order.Payment.Pay();

            foreach (var product in order.Products)
            {
                product.SoldCount++;
            }

            TotalIncome += order.GetTotalPrice();

            Console.WriteLine($"Processed Order ID: {order.OrderId}");
        }

        public void CancelOrder(Order order)
        {
            CancelledOrders.Push(order);

            Console.WriteLine($"Order {order.OrderId} cancelled.");
        }

        public void ReturnOrder(Order order)
        {
            CancelledOrders.Push(order);

            foreach (var product in order.Products)
            {
                Products[product.ProductId].Stock++;
            }

            Console.WriteLine($"Order {order.OrderId} returned.");
        }

        public void ShowCustomerOrders(int customerId)
        {
            Customer customer = Customers
                .FirstOrDefault(c => c.CustomerId == customerId);

            if (customer == null)
            {
                throw new CustomerNotFoundException(
                    "Customer not found.");
            }

            Console.WriteLine($"Orders for {customer.FullName}");

            foreach (var order in customer.Orders)
            {
                Console.WriteLine(
                    $"Order ID: {order.OrderId} | Total: {order.GetTotalPrice()}");
            }
        }

        public void ShowBestSellingProducts()
        {
            var bestProducts = Products.Values
                .OrderByDescending(p => p.SoldCount);

            Console.WriteLine("Best Selling Products:");

            foreach (var product in bestProducts)
            {
                Console.WriteLine(
                    $"{product.Name} | Sold: {product.SoldCount}");
            }
        }

        public void CalculateTotalIncome()
        {
            Console.WriteLine($"Total Income: {TotalIncome}");
        }
    }
}