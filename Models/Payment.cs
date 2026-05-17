using OnlineShopManagement.Exceptions;

namespace OnlineShopManagement.Models
{
    public class Payment
    {
        public decimal Amount { get; set; }
        public bool IsPaid { get; set; }

        public Payment(decimal amount)
        {
            if (amount <= 0)
            {
                throw new InvalidPaymentAmountException("Invalid payment amount.");
            }

            Amount = amount;
            IsPaid = false;
        }

        public void Pay()
        {
            IsPaid = true;
        }
    }
}