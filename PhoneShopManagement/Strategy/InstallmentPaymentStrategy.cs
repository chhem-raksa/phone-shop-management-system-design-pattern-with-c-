namespace PhoneShopManagement.Strategy
{
    public class InstallmentPaymentStrategy : IPaymentStrategy
    {
        private int _months;
        private decimal _interestRate;

        public InstallmentPaymentStrategy(int months, decimal interestRate)
        {
            _months = months;
            _interestRate = interestRate;
        }

        public decimal CalculateTotal(decimal baseAmount)
        {
            decimal interest = baseAmount * (_interestRate / 100);
            return baseAmount + interest;
        }

        public decimal CalculateMonthlyPayment(decimal baseAmount)
        {
            decimal total = CalculateTotal(baseAmount);
            return total / _months;
        }

        public string GetPaymentType()
        {
            return $"Installment ({_months} months)";
        }

        public int GetMonths()
        {
            return _months;
        }

        public decimal GetInterestRate()
        {
            return _interestRate;
        }
    }
}
