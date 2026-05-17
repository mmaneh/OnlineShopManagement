using System.Collections.Generic;

namespace OnlineShopManagement.Models
{
    public class PickupOrder : Order
    {
        public string PickupLocation { get; set; }

        public PickupOrder(int orderId, Customer customer, List<Product> products, string pickupLocation)
            : base(orderId, customer, products)
        {
            PickupLocation = pickupLocation;
        }

        public override void ShowOrderType()
        {
            Console.WriteLine("Pickup Order");
        }
    }
}