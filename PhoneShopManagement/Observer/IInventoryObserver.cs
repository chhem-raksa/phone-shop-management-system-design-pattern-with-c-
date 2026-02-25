namespace PhoneShopManagement.Observer
{
    public interface IInventoryObserver
    {
        void Update(string message, int phoneId, int currentStock);
    }
}