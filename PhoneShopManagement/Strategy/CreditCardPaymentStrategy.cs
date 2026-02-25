namespace PhoneShopManagement.Strategy
{
    public class CreditCardPaymentStrategy : IPaymentStrategy
    {
        private decimal _processingFeePercentage;

        public CreditCardPaymentStrategy(decimal processingFeePercentage = 2.5m)
        {
            _processingFeePercentage = processingFeePercentage;
        }

        public decimal CalculateTotal(decimal baseAmount)
        {
            decimal fee = baseAmount * (_processingFeePercentage / 100);
            return baseAmount + fee;
        }

        public string GetPaymentType()
        {
            return "Credit Card";
        }
    }
}