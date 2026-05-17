using System;

namespace OnlineShopManagement.Exceptions
{
    public class InvalidPaymentAmountException : Exception
    {
        public InvalidPaymentAmountException(string message)
            : base(message)
        {
        }
    }
}