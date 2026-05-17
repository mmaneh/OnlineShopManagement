using System.Collections.Generic;

namespace OnlineShopManagement.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string FullName { get; set; }

        public List<Order> Orders { get; set; }

        public Customer(int customerId, string fullName)
        {
            CustomerId = customerId;
            FullName = fullName;
            Orders = new List<Order>();
        }

        public override string ToString()
        {
            return $"{CustomerId} - {FullName}";
        }
    }
}