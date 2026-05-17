using System;

namespace OnlineShopManagement.Exceptions
{
    public class OutOfStockException : Exception
    {
        public OutOfStockException(string message)
            : base(message)
        {
        }
    }
}