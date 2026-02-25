namespace PhoneShopManagement.Strategy
{
    public interface IPaymentStrategy
    {
        decimal CalculateTotal(decimal baseAmount);
        string GetPaymentType();
    }
}
