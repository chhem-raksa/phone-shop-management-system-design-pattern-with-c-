namespace PhoneShopManagement.Strategy
{
    public class PaymentContext
    {
        private IPaymentStrategy _strategy;

        public void SetStrategy(IPaymentStrategy strategy)
        {
            _strategy = strategy;
        }

        public decimal ExecuteStrategy(decimal baseAmount)
        {
            if (_strategy == null)
            {
                return baseAmount;
            }
            return _strategy.CalculateTotal(baseAmount);
        }

        public string GetPaymentType()
        {
            return _strategy?.GetPaymentType() ?? "Unknown";
        }
    }
}