using System.Collections.Generic;

namespace PhoneShopManagement.Observer
{
    public class InventorySubject
    {
        private List<IInventoryObserver> _observers = new List<IInventoryObserver>();
        private int _lowStockThreshold = 10;

        public void Attach(IInventoryObserver observer)
        {
            if (!_observers.Contains(observer))
            {
                _observers.Add(observer);
            }
        }

        public void Detach(IInventoryObserver observer)
        {
            _observers.Remove(observer);
        }

        public void NotifyObservers(string message, int phoneId, int currentStock)
        {
            foreach (var observer in _observers)
            {
                observer.Update(message, phoneId, currentStock);
            }
        }

        public void CheckStockLevel(int phoneId, int currentStock)
        {
            if (currentStock <= 0)
            {
                NotifyObservers("OUT OF STOCK ALERT", phoneId, currentStock);
            }
            else if (currentStock <= _lowStockThreshold)
            {
                NotifyObservers("LOW STOCK WARNING", phoneId, currentStock);
            }
        }

        public void SetLowStockThreshold(int threshold)
        {
            _lowStockThreshold = threshold;
        }
    }
}
