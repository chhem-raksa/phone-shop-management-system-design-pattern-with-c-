namespace PhoneShopManagement.Strategy
{
    public class CashPaymentStrategy : IPaymentStrategy
    {
        private decimal _discountPercentage;

        public CashPaymentStrategy(decimal discountPercentage = 0)
        {
            _discountPercentage = discountPercentage;
        }

        public decimal CalculateTotal(decimal baseAmount)
        {
            decimal discount = baseAmount * (_discountPercentage / 100);
            return baseAmount - discount;
        }

        public string GetPaymentType()
        {
            return "Cash";
        }
    }
}