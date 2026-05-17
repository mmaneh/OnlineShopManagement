using System;
using System.Collections.Generic;
using System.Linq;

namespace OnlineShopManagement.Models
{
    public abstract class Order
    {
        public int OrderId { get; set; }
        public Customer Customer { get; set; }
        public List<Product> Products { get; set; }
        public Payment Payment { get; set; }
        public DateTime OrderDate { get; set; }

        protected Order(int orderId, Customer customer, List<Product> products)
        {
            OrderId = orderId;
            Customer = customer;
            Products = products;

            decimal total = products.Sum(p => p.Price);

            Payment = new Payment(total);

            OrderDate = DateTime.Now;
        }

        public decimal GetTotalPrice()
        {
            return Products.Sum(p => p.Price);
        }

        public abstract void ShowOrderType();
    }
}