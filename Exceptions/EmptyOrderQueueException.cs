using System;

namespace OnlineShopManagement.Exceptions
{
    public class EmptyOrderQueueException : Exception
    {
        public EmptyOrderQueueException(string message)
            : base(message)
        {
        }
    }
}