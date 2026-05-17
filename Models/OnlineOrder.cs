using System.Collections.Generic;

namespace OnlineShopManagement.Models
{
    public class OnlineOrder : Order
    {
        public string DeliveryAddress { get; set; }

        public OnlineOrder(int orderId, Customer customer, List<Product> products, string deliveryAddress)
            : base(orderId, customer, products)
        {
            DeliveryAddress = deliveryAddress;
        }

        public override void ShowOrderType()
        {
            Console.WriteLine("Online Order");
        }
    }
}