using System;

namespace OnlineShopManagement.Exceptions
{
    public class CustomerNotFoundException : Exception
    {
        public CustomerNotFoundException(string message)
            : base(message)
        {
        }
    }
}